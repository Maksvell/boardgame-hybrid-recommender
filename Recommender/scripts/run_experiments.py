"""Офлайн-експеримент: підбір параметрів на валідаційній вибірці та порівняння моделей на тестовій.

Запуск:  python -m scripts.run_experiments --data data/bgg_subset --out results
"""
from __future__ import annotations

import argparse
import itertools
import json
import time
from pathlib import Path

import numpy as np
import pandas as pd
import scipy.sparse as sp

from recommender.data import Dataset
from recommender.evaluation import evaluate, holdout_split
from recommender.models import (ALSRecommender, CascadeHybrid, ContentRecommender, ItemKNNRecommender,
                                PopularityRecommender, SwitchingHybrid, WeightedHybrid)
from recommender.rerank import Reranker

K = 10
DELTA_ILD = 0.6          # δ_min у (3.8)


def log(*a):
    print(time.strftime("%H:%M:%S"), *a, flush=True)


def fit_base(tr: Dataset, als_params: dict, knn_params: dict) -> dict:
    t = {}
    out = {}
    for name, ctor in (("popularity", lambda: PopularityRecommender()), ("content", lambda: ContentRecommender()),
                       ("itemknn", lambda: ItemKNNRecommender(**knn_params)), ("als", lambda: ALSRecommender(**als_params))):
        t0 = time.time(); out[name] = ctor().fit(tr); t[name] = time.time() - t0
        log(f"  {name}: {t[name]:.1f} с")
    out["_fit_time"] = t
    return out


def build_hybrids(b: dict, tr: Dataset, P: dict) -> dict:
    cb, als, knn, pop = b["content"], b["als"], b["itemknn"], b["popularity"]
    return {"weighted_hybrid": WeightedHybrid(cb, als, knn, pop, **P["weighted_hybrid"]).fit(tr),
            "switching_hybrid": SwitchingHybrid(cb, als, **P["switching_hybrid"]).fit(tr),
            "cascade_hybrid": CascadeHybrid(cb, als, **P["cascade_hybrid"]).fit(tr)}


def ev(model, ds, split, X, cold=None):
    return evaluate(lambda row, k: model.recommend(row, k), ds, split, X, K, cold_history=cold)


def objective(m, ds, split, X):
    w = ev(m, ds, split, X); c = ev(m, ds, split, X, cold=3)
    j = 0.5 * w["ndcg"] + 0.5 * c["ndcg"]
    return (j if min(w["ild"], c["ild"]) >= DELTA_ILD else -1.0), w, c


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--data", type=Path, default=Path("data/bgg_subset"))
    ap.add_argument("--out", type=Path, default=Path("results"))
    ap.add_argument("--eval-users", type=int, default=3000)
    ap.add_argument("--val-users", type=int, default=1500)
    a = ap.parse_args()
    a.out.mkdir(parents=True, exist_ok=True)
    ds = Dataset.load(a.data)
    log(f"дані: {ds.n_users} користувачів, {ds.n_items} ігор, {ds.R.nnz} оцінок")

    # ---------------- поділ: навчальна / валідаційна / тестова ----------------
    test_split = holdout_split(ds.R, 0.2, ds.positive_threshold, n_eval_users=a.eval_users, seed=1)
    train_full = ds.with_ratings(test_split.train)
    val_split = holdout_split(test_split.train, 0.2, ds.positive_threshold, n_eval_users=a.val_users, seed=2)
    train_val = ds.with_ratings(val_split.train)
    split_info = {"train": int(test_split.train.nnz), "test": int(test_split.test.nnz),
                  "val_train": int(val_split.train.nnz), "val": int(val_split.test.nnz),
                  "eval_users": len(test_split.users), "val_users": len(val_split.users)}
    log("поділ:", split_info)

    # ---------------- 1. підбір параметрів базових моделей ----------------
    log("підбір параметрів ALS і item-kNN на валідаційній вибірці")
    Xref = ContentRecommender().fit(train_val).X
    tuning = []
    best_als, best_s = None, -1
    for f, reg in itertools.product([32, 64, 128], [0.05, 0.5]):
        p = {"factors": f, "reg": reg, "alpha": 20.0, "iterations": 10}
        m = ALSRecommender(**p).fit(train_val); r = ev(m, ds, val_split, Xref)
        tuning.append({"model": "als", **p, **r}); log(f"  ALS {p} NDCG={r['ndcg']:.4f}")
        if r["ndcg"] > best_s:
            best_s, best_als = r["ndcg"], p
    best_knn, best_s = None, -1
    for kn, sh in itertools.product([50, 100, 200], [0.0, 10.0]):
        p = {"k_neighbors": kn, "shrink": sh}
        m = ItemKNNRecommender(**p).fit(train_val); r = ev(m, ds, val_split, Xref)
        tuning.append({"model": "itemknn", **p, **r}); log(f"  kNN {p} NDCG={r['ndcg']:.4f}")
        if r["ndcg"] > best_s:
            best_s, best_knn = r["ndcg"], p

    # ---------------- 2. підбір параметрів гібридів за (3.9) ----------------
    log("підбір параметрів гібридних моделей")
    b = fit_base(train_val, best_als, best_knn)
    cb, als, knn, pop = b["content"], b["als"], b["itemknn"], b["popularity"]
    best = {}
    grids = {
        "weighted_hybrid": [dict(w_content=wc, w_neighborhood=wn, theta=th)
                            for wc, wn, th in itertools.product([0.0, 0.05, 0.1, 0.2], [0.0, 0.3, 0.5], [0, 3, 10])],
        "switching_hybrid": [dict(threshold=t) for t in [1, 2, 3, 5, 10]],
        "cascade_hybrid": [dict(n_candidates=n, second_weight=w) for n, w in itertools.product([30, 50, 100], [0.1, 0.3, 0.5])],
    }
    for name, grid in grids.items():
        bj = -2
        for p in grid:
            if name == "weighted_hybrid":
                m = WeightedHybrid(cb, als, knn, pop, **p).fit(train_val)
            elif name == "switching_hybrid":
                m = SwitchingHybrid(cb, als, **p).fit(train_val)
            else:
                m = CascadeHybrid(cb, als, **p).fit(train_val)
            j, w, c = objective(m, ds, val_split, cb.X)
            tuning.append({"model": name, **p, "J": j, "ndcg_warm": w["ndcg"], "ndcg_cold": c["ndcg"],
                           "ild_warm": w["ild"], "ild_cold": c["ild"]})
            log(f"  {name} {p} J={j:.4f}")
            if j > bj:
                bj, best[name] = j, p

    # ---------------- 3. переранжування (3.6), (2.12) ----------------
    log("підбір параметрів переранжування")
    wh = WeightedHybrid(cb, als, knn, pop, **best["weighted_hybrid"]).fit(train_val)
    rr_rows = []
    for beta, l3 in itertools.product([1.0, 0.9, 0.8, 0.7, 0.5], [0.0, 0.1, 0.2]):
        rr = Reranker(train_val, cb.X, lambdas=(1 - l3, 0.0, l3), beta=beta)
        r = evaluate(lambda row, k: rr.recommend(wh, row, k), ds, val_split, cb.X, K)
        rr_rows.append({"beta": beta, "lambda_novelty": l3, **r}); log(f"  beta={beta} l3={l3} NDCG={r['ndcg']:.4f} ILD={r['ild']:.3f}")
    rr_df = pd.DataFrame(rr_rows)
    base_ndcg = rr_df.query("beta == 1.0 and lambda_novelty == 0.0")["ndcg"].iloc[0]
    ok = rr_df[rr_df["ndcg"] >= 0.97 * base_ndcg].copy()
    ok["gain"] = ok["ild"] / rr_df["ild"].max() + ok["novelty"] / rr_df["novelty"].max()
    rb = ok.sort_values("gain", ascending=False).iloc[0]
    best["reranker"] = {"lambdas": [float(1 - rb["lambda_novelty"]), 0.0, float(rb["lambda_novelty"])], "beta": float(rb["beta"])}
    rr_df.to_csv(a.out / "rerank_val.csv", index=False)
    best["als"], best["itemknn"] = best_als, best_knn
    json.dump(best, open(a.out / "best_params.json", "w"), indent=2, ensure_ascii=False)
    pd.DataFrame(tuning).to_csv(a.out / "tuning_val.csv", index=False)
    log("найкращі параметри:", best)

    # ---------------- 4. фінальне порівняння на тестовій вибірці ----------------
    log("побудова моделей на повній навчальній вибірці")
    b = fit_base(train_full, best_als, best_knn)
    fit_time = b.pop("_fit_time")
    hy = build_hybrids(b, train_full, best)
    cb = b["content"]
    rr = Reranker(train_full, cb.X, lambdas=tuple(best["reranker"]["lambdas"]), beta=best["reranker"]["beta"])
    models = {**b, **hy}
    rows = []
    for scen, cold in (("warm", None), ("cold3", 3)):
        for name, m in models.items():
            r = ev(m, ds, test_split, cb.X, cold); rows.append({"scenario": scen, "model": name, **r})
            log(f"  {scen} {name}: NDCG={r['ndcg']:.4f} P={r['precision']:.4f}")
        r = evaluate(lambda row, k: rr.recommend(hy["weighted_hybrid"], row, k), ds, test_split, cb.X, K, cold_history=cold)
        rows.append({"scenario": scen, "model": "weighted_hybrid+rerank", **r})
        log(f"  {scen} weighted_hybrid+rerank: NDCG={r['ndcg']:.4f}")
    pd.DataFrame(rows).to_csv(a.out / "test_results.csv", index=False)

    # крива холодного старту
    rows = []
    for h in (1, 2, 3, 5, 10, 20):
        for name in ("popularity", "content", "itemknn", "als", "weighted_hybrid", "switching_hybrid"):
            r = ev(models[name], ds, test_split, cb.X, h)
            rows.append({"history": h, "model": name, **r})
        log(f"  холодний старт, історія {h}")
    pd.DataFrame(rows).to_csv(a.out / "cold_curve.csv", index=False)

    # ---------------- 5. холодний старт гри ----------------
    log("холодний старт нових ігор")
    rng = np.random.default_rng(3)
    cnt = np.asarray((train_full.R > 0).sum(axis=0)).ravel()
    new_items = np.sort(rng.choice(np.where(cnt >= 20)[0], int(0.1 * ds.n_items), replace=False))
    Rn = train_full.R.tolil(copy=True)
    Rn[:, new_items] = 0
    Rn = Rn.tocsr(); Rn.eliminate_zeros()
    tr_new = ds.with_ratings(Rn)
    bn = fit_base(tr_new, best_als, best_knn); bn.pop("_fit_time")
    hn = build_hybrids(bn, tr_new, best)
    new_set = set(new_items.tolist())
    rows = []
    for name, m in {**bn, **hn}.items():
        hit, share, users = [], [], 0
        for u in test_split.users:
            row = Rn[u]
            rel = set(test_split.test[u].indices[test_split.test[u].data >= ds.positive_threshold]) & new_set
            rec = m.recommend(row, K)
            share.append(len(set(rec.tolist()) & new_set) / K)
            if rel:
                users += 1
                rec50 = m.recommend(row, 50)
                hit.append(len(set(rec50.tolist()) & rel) / len(rel))
        rows.append({"model": name, "new_item_recall@50": float(np.mean(hit)) if hit else 0.0,
                     "new_items_share@10": float(np.mean(share)), "users": users})
        log(f"  {name}: recall@50 нових ігор = {rows[-1]['new_item_recall@50']:.4f}, частка = {rows[-1]['new_items_share@10']:.4f}")
    pd.DataFrame(rows).to_csv(a.out / "item_cold.csv", index=False)

    # ---------------- 6. швидкодія ----------------
    perf = []
    sample = test_split.users[:300]
    for name, m in models.items():
        t0 = time.perf_counter()
        for u in sample:
            m.recommend(test_split.train[u], K)
        perf.append({"model": name, "fit_s": fit_time.get(name, 0.0), "ms_per_request": (time.perf_counter() - t0) / len(sample) * 1000})
    t0 = time.perf_counter()
    for u in sample:
        rr.recommend(hy["weighted_hybrid"], test_split.train[u], K)
    perf.append({"model": "weighted_hybrid+rerank", "fit_s": 0.0, "ms_per_request": (time.perf_counter() - t0) / len(sample) * 1000})
    pd.DataFrame(perf).to_csv(a.out / "performance.csv", index=False)
    json.dump(split_info, open(a.out / "split_info.json", "w"), indent=2)
    log("готово")


if __name__ == "__main__":
    main()
