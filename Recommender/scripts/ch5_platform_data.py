"""Розділ 5: набір даних того самого складу, що й база платформи після import_to_db.py, без PostgreSQL.

Повторює вибір ігор і користувачів та генерацію відгуків, покупок і переглядів зі скрипта імпорту
(те саме зерно 42), а потім зводить взаємодії до переваги функцією preference (формула (2.10)),
як це робить load_db. Результат зберігається у форматі Dataset.

Запуск:  python -m scripts.ch5_platform_data --raw data --out data/platform_sim/bgg_subset
"""
from __future__ import annotations

import argparse
import json
from pathlib import Path

import numpy as np
import pandas as pd
import scipy.sparse as sp

from recommender.data import Dataset, load_bgg, preference


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--raw", type=Path, default=Path("data"))
    ap.add_argument("--out", type=Path, default=Path("data/platform_sim/bgg_subset"))
    ap.add_argument("--games", type=int, default=1000)
    ap.add_argument("--users", type=int, default=2000)
    ap.add_argument("--min-user-ratings", type=int, default=15)
    ap.add_argument("--buy-share", type=float, default=0.35)
    a = ap.parse_args()
    rng = np.random.default_rng(42)

    games = pd.read_csv(a.raw / "games.csv").sort_values("NumUserRatings", ascending=False).head(a.games)
    ids = pd.Index(games.sort_values("BGGId")["BGGId"])
    ratings = pd.read_csv(a.raw / "user_ratings.csv", dtype={"BGGId": "int32", "Rating": "float32", "Username": "str"})
    ratings = ratings[ratings["BGGId"].isin(ids)].groupby(["Username", "BGGId"], as_index=False)["Rating"].max()
    counts = ratings["Username"].value_counts()
    eligible = counts[counts >= a.min_user_ratings].index.to_numpy()
    chosen = np.sort(rng.choice(eligible, min(a.users, len(eligible)), replace=False))
    ratings = ratings[ratings["Username"].isin(chosen)].reset_index(drop=True)

    # ті самі виклики генератора, що й у import_to_db.py (ціни, залишки, дати)
    rng.normal(0, 6, len(games)); rng.choice(6, len(games))
    ratings["stars"] = (ratings["Rating"] / 2).round().clip(1, 5).astype(int)
    ratings["date"] = rng.integers(3600, 730 * 24 * 3600, len(ratings))
    bought = ratings[(ratings["Rating"] >= 7) & (rng.random(len(ratings)) < a.buy_share)]
    n_orders = sum((len(g) + 2) // 3 for _, g in bought.groupby("Username"))

    views = []
    for r in ratings.itertuples():
        views.append((r.Username, r.BGGId, int(rng.integers(1, 4))))
    pop = ratings["BGGId"].value_counts().index.to_numpy()[:200]
    for u in chosen:
        for p in rng.choice(pop, 3, replace=False):
            views.append((u, int(p), 1))
    vw = pd.DataFrame(views, columns=["user_id", "item_id", "v"]).groupby(["user_id", "item_id"], as_index=False)["v"].sum()

    rv = ratings.rename(columns={"Username": "user_id", "BGGId": "item_id"})[["user_id", "item_id", "stars"]]
    rv["rating"] = rv["stars"] * 2.0
    bo = bought.rename(columns={"Username": "user_id", "BGGId": "item_id"})[["user_id", "item_id"]].assign(bought=1)
    inter = rv[["user_id", "item_id", "rating"]].merge(bo, how="outer", on=["user_id", "item_id"]) \
                                              .merge(vw, how="outer", on=["user_id", "item_id"])
    inter["bought"] = inter["bought"].fillna(0); inter["v"] = inter["v"].fillna(0)
    pref = preference(inter["rating"], inter["bought"], inter["v"])

    base = load_bgg(a.raw, a.games, min_user_ratings=10 ** 9, max_users=None)   # лише ігри та ознаки
    users = np.sort(inter["user_id"].unique())
    R = sp.csr_matrix((pref, (pd.Index(users).get_indexer(inter["user_id"]),
                              pd.Index(base.item_ids).get_indexer(inter["item_id"]))),
                      shape=(len(users), len(base.item_ids)))
    R.eliminate_zeros()
    items = base.items.copy()
    items["num_ratings"] = np.asarray((R > 0).sum(axis=0)).ravel()
    ds = Dataset(base.item_ids, users, R.tocsr(), items, base.blocks, base.block_names)
    ds.save(a.out)
    info = {"games": int(ds.n_items), "users": int(ds.n_users), "reviews": int(len(ratings)),
            "orders": int(n_orders), "order_items": int(len(bought)), "views": int(vw["v"].sum()),
            "interactions": int(R.nnz), "positive": int((R.data >= 7).sum())}
    json.dump(info, open(a.out.parent / "info.json", "w"), indent=2)
    print(info)


if __name__ == "__main__":
    main()
