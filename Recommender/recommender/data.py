"""Структура даних, з якою працюють усі моделі, та завантаження з BoardGameGeek / PostgreSQL."""
from __future__ import annotations

from dataclasses import dataclass, field
from pathlib import Path

import numpy as np
import pandas as pd
import scipy.sparse as sp


@dataclass
class Dataset:
    """Матриця взаємодій R (користувачі x ігри) та опис ігор.

    item_ids  - зовнішні ідентифікатори ігор (BGGId або Product.Id магазину), індекс = номер стовпця R
    user_ids  - зовнішні ідентифікатори користувачів, індекс = номер рядка R
    R         - оцінки/переваги r_ui (0 = взаємодії немає)
    items     - DataFrame з атрибутами ігор у тому ж порядку, що й item_ids
    blocks    - бінарні блоки ознак: genre, category, theme, mechanic (ігри x значення)
    """
    item_ids: np.ndarray
    user_ids: np.ndarray
    R: sp.csr_matrix
    items: pd.DataFrame
    blocks: dict[str, sp.csr_matrix] = field(default_factory=dict)
    block_names: dict[str, list[str]] = field(default_factory=dict)
    positive_threshold: float = 7.0

    @property
    def n_users(self) -> int:
        return self.R.shape[0]

    @property
    def n_items(self) -> int:
        return self.R.shape[1]

    def with_ratings(self, R: sp.csr_matrix) -> "Dataset":
        """Копія з іншою матрицею взаємодій (для навчальної/тестової вибірок)."""
        return Dataset(self.item_ids, self.user_ids, R.tocsr(), self.items, self.blocks,
                       self.block_names, self.positive_threshold)

    def positives(self, R: sp.csr_matrix | None = None) -> sp.csr_matrix:
        R = self.R if R is None else R
        P = R.copy()
        P.data = (P.data >= self.positive_threshold).astype(np.float32)
        P.eliminate_zeros()
        return P

    def item_index(self) -> dict:
        return {iid: k for k, iid in enumerate(self.item_ids)}

    def user_index(self) -> dict:
        return {uid: k for k, uid in enumerate(self.user_ids)}

    # ---------- збереження ----------
    def save(self, path: Path) -> None:
        path.mkdir(parents=True, exist_ok=True)
        sp.save_npz(path / "R.npz", self.R)
        for name, m in self.blocks.items():
            sp.save_npz(path / f"block_{name}.npz", m)
        np.save(path / "item_ids.npy", self.item_ids)
        np.save(path / "user_ids.npy", self.user_ids)
        self.items.to_pickle(path / "items.pkl")
        pd.Series({k: "|".join(v) for k, v in self.block_names.items()}).to_json(path / "block_names.json")

    @classmethod
    def load(cls, path: Path, positive_threshold: float = 7.0) -> "Dataset":
        names = pd.read_json(path / "block_names.json", typ="series").to_dict()
        blocks = {k: sp.load_npz(path / f"block_{k}.npz").tocsr() for k in names}
        return cls(np.load(path / "item_ids.npy", allow_pickle=True),
                   np.load(path / "user_ids.npy", allow_pickle=True),
                   sp.load_npz(path / "R.npz").tocsr(),
                   pd.read_pickle(path / "items.pkl"),
                   blocks, {k: v.split("|") for k, v in names.items()}, positive_threshold)


# ---------------------------------------------------------------------------
# BoardGameGeek
# ---------------------------------------------------------------------------
BGG_GENRES = ["Cat:Thematic", "Cat:Strategy", "Cat:War", "Cat:Family", "Cat:CGS",
              "Cat:Abstract", "Cat:Party", "Cat:Childrens"]


def _onehot_block(df: pd.DataFrame, order: pd.Index) -> tuple[sp.csr_matrix, list[str]]:
    df = df.set_index("BGGId").reindex(order).fillna(0)
    cols = [c for c in df.columns if df[c].sum() > 0]
    return sp.csr_matrix(df[cols].to_numpy(dtype=np.float32)), [c.replace("Theme_", "") for c in cols]


def load_bgg(raw_dir: Path, n_items: int = 3000, min_user_ratings: int = 10,
             max_users: int | None = 60000, seed: int = 42) -> Dataset:
    """Формує підмножину набору BoardGameGeek: n_items ігор з найбільшою кількістю оцінок
    і користувачів, які оцінили щонайменше min_user_ratings з них."""
    games = pd.read_csv(raw_dir / "games.csv")
    games = games.sort_values("NumUserRatings", ascending=False).head(n_items)
    games = games.sort_values("BGGId").reset_index(drop=True)
    order = pd.Index(games["BGGId"])

    ratings = pd.read_csv(raw_dir / "user_ratings.csv",
                          dtype={"BGGId": "int32", "Rating": "float32", "Username": "str"})
    ratings = ratings[ratings["BGGId"].isin(order)]
    ratings = ratings.groupby(["Username", "BGGId"], as_index=False)["Rating"].max()
    counts = ratings["Username"].value_counts()
    users = counts[counts >= min_user_ratings].index.to_numpy()
    if max_users and len(users) > max_users:
        users = np.random.default_rng(seed).choice(users, max_users, replace=False)
    users = np.sort(users)
    ratings = ratings[ratings["Username"].isin(users)]

    uidx = pd.Index(users)
    rows = uidx.get_indexer(ratings["Username"])
    cols = order.get_indexer(ratings["BGGId"])
    R = sp.csr_matrix((ratings["Rating"].clip(1, 10).to_numpy(np.float32), (rows, cols)),
                      shape=(len(users), len(order)))

    blocks, names = {}, {}
    g = games[["BGGId"] + BGG_GENRES].copy()
    g.columns = ["BGGId"] + [c.split(":")[1] for c in BGG_GENRES]
    blocks["genre"], names["genre"] = _onehot_block(g, order)
    for key, fname in (("category", "subcategories.csv"), ("theme", "themes.csv"), ("mechanic", "mechanics.csv")):
        blocks[key], names[key] = _onehot_block(pd.read_csv(raw_dir / fname), order)

    items = pd.DataFrame({
        "item_id": games["BGGId"].to_numpy(),
        "name": games["Name"],
        "description": games["Description"].fillna(""),
        "year": games["YearPublished"].clip(lower=1950),
        "weight": games["GameWeight"],
        "rating": games["AvgRating"],
        "min_players": games["MinPlayers"].clip(1, 20),
        "max_players": games["MaxPlayers"].clip(1, 20),
        "play_time": games["MfgPlaytime"].clip(5, 360),
        "age": games["MfgAgeRec"].clip(0, 21),
        "num_ratings": games["NumUserRatings"],
        "image": games["ImagePath"],
        "is_active": True,
    })
    # одна гра без механік/тем не повинна ламати нормування
    return Dataset(order.to_numpy(), users, R, items, blocks, names)


# ---------------------------------------------------------------------------
# PostgreSQL інтернет-магазину
# ---------------------------------------------------------------------------
SQL_ITEMS = '''
SELECT p."Id" AS item_id, p."Name" AS name, COALESCE(p."Description", '') AS description,
       p."Rating" * 2 AS rating, p."IsActive" AS is_active, p."BggId" AS bgg_id,
       gi."Id" AS game_info_id, gi."MinAmountOfPlayers" AS min_players, gi."MaxAmountOfPlayers" AS max_players,
       gi."AgeLimit" AS age, gi."Weight" AS weight, gi."YearPublished" AS year,
       COALESCE(gi."MaxPlayTime", gi."MinPlayTime") AS play_time
FROM "Products" p JOIN "GameInfos" gi ON gi."ProductId" = p."Id"
WHERE p."ProductTypeId" = (SELECT "Id" FROM "ProductTypes" WHERE "Name" = 'Game')
'''
SQL_LINKS = {
    "genre":    'SELECT gg."GameInfoId" AS game_info_id, g."Name" AS name FROM "GenreGames" gg JOIN "Genres" g ON g."Id" = gg."GenreId"',
    "category": 'SELECT cg."GameInfoId" AS game_info_id, c."Name" AS name FROM "CategoryGames" cg JOIN "Category" c ON c."Id" = cg."CategoryId"',
    "mechanic": 'SELECT mg."GameInfoId" AS game_info_id, m."Name" AS name FROM "MechanicGames" mg JOIN "Mechanics" m ON m."Id" = mg."MechanicId"',
    "theme":    'SELECT gi."Id" AS game_info_id, t."Name" AS name FROM "ThemeProducts" tp JOIN "Themes" t ON t."Id" = tp."ThemeId" JOIN "GameInfos" gi ON gi."ProductId" = tp."ProductId"',
}
# формула (3.1): оцінка у відгуку, покупка, перегляди -> одна величина переваги за шкалою 1..10
SQL_INTERACTIONS = '''
WITH rv AS (SELECT "UserId" u, "ProductId" i, MAX("Rating") * 2.0 AS r FROM "Reviews" GROUP BY 1, 2),
     bo AS (SELECT o."UserId" u, po."ProductId" i, 1 AS b FROM "Orders" o
            JOIN "ProductOrders" po ON po."OrderId" = o."Id" GROUP BY 1, 2),
     vw AS (SELECT "UserId" u, "ProductId" i, COUNT(*) AS v FROM "ProductViews" GROUP BY 1, 2)
SELECT COALESCE(rv.u, bo.u, vw.u) AS user_id, COALESCE(rv.i, bo.i, vw.i) AS item_id,
       rv.r AS rating, COALESCE(bo.b, 0) AS bought, COALESCE(vw.v, 0) AS views
FROM rv FULL JOIN bo ON rv.u = bo.u AND rv.i = bo.i
        FULL JOIN vw ON COALESCE(rv.u, bo.u) = vw.u AND COALESCE(rv.i, bo.i) = vw.i
'''


def preference(rating: pd.Series, bought: pd.Series, views: pd.Series,
               w: tuple[float, float, float] = (1.0, 7.0, 1.0)) -> np.ndarray:
    """Формула (3.1). Явна оцінка має пріоритет; без неї покупка дає позитивну перевагу (7),
    а перегляди - слабку (до 6, тобто нижче порогу позитивної взаємодії)."""
    implicit = np.maximum(w[1] * bought, np.minimum(6.0, 3.0 + w[2] * np.log1p(views)))
    implicit = np.where((bought == 0) & (views == 0), 0.0, implicit)
    return np.where(rating.notna(), w[0] * rating.fillna(0), implicit).astype(np.float32)


def load_db(database_url: str, positive_threshold: float = 7.0) -> Dataset:
    from sqlalchemy import create_engine
    eng = create_engine(database_url)
    with eng.connect() as con:
        items = pd.read_sql(SQL_ITEMS, con).sort_values("item_id").reset_index(drop=True)
        links = {}
        for k, q in SQL_LINKS.items():
            try:
                links[k] = pd.read_sql(q, con)
            except Exception:          # таблиці може ще не бути (наприклад, механік)
                con.rollback()
                links[k] = pd.DataFrame(columns=["game_info_id", "name"])
        inter = pd.read_sql(SQL_INTERACTIONS, con)
    order = pd.Index(items["game_info_id"])
    blocks, names = {}, {}
    for k, df in links.items():
        vals = sorted(df["name"].unique())
        m = sp.csr_matrix((np.ones(len(df), np.float32),
                           (order.get_indexer(df["game_info_id"]), pd.Index(vals).get_indexer(df["name"]))),
                          shape=(len(items), max(len(vals), 1)))
        m.data[:] = 1.0
        blocks[k], names[k] = m, vals or ["-"]
    inter = inter[inter["item_id"].isin(items["item_id"])]
    users = np.sort(inter["user_id"].unique())
    pref = preference(inter["rating"], inter["bought"], inter["views"])
    R = sp.csr_matrix((pref, (pd.Index(users).get_indexer(inter["user_id"]),
                              pd.Index(items["item_id"]).get_indexer(inter["item_id"]))),
                      shape=(len(users), len(items)))
    R.eliminate_zeros()
    items["num_ratings"] = np.asarray((R > 0).sum(axis=0)).ravel()
    for c, d in (("weight", 2.5), ("year", 2015), ("play_time", 60), ("age", 10), ("min_players", 1), ("max_players", 4)):
        items[c] = items[c].fillna(d)
    return Dataset(items["item_id"].to_numpy(), users, R.tocsr(), items, blocks, names, positive_threshold)
