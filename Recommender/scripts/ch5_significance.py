"""Розділ 5: відтворення фінального порівняння, статистична значущість різниць і час повного перерахунку.

Запуск:  python -m scripts.ch5_significance --data data/bgg_subset --params results_orig/best_params.json --out results_ch5
"""
from __future__ import annotations

import argparse
import json
import pickle
import time
from pathlib import Path

import numpy as np
import pandas as pd
from scipy import stats

from recommender.data import Dataset
from recommender.evaluation import holdout_split, truncate_history
from recommender.metrics import ild, ndcg_at_k, precision_at_k
from recommender.models import (ALSRecommender, ContentRecommender, ItemKNNRecommender, PopularityRecommender,
                                WeightedHybrid)
from recommender.registry import ModelRegistry, default_params
from recommender.rerank import Reranker

K = 10


def log(*a):
    print(time.strftime("%H:%M:%S"), *a, flush=True)


def per_user(fn, ds, split, X, cold=None, seed=42):
    """Ті самі кроки, що й evaluation.evaluate, але повертає метрики кожного користувача."""
    rng = np.random.default_rng(seed)
    out = []
    for u in split.users:
        row = split.train[u]
        if cold is not None:
            row = truncate_history(row, cold, rng)
        rel = set(split.test[u].indices[split.test[u].data >= ds.positive_threshold])
        if not rel:
            continue
        rec = np.asarray(fn(row, K))
        V = X[rec]
        out.append((u, ndcg_at_k(rec, rel, K), precision_at_k(rec, rel, K), ild(rec, np.asarray((V @ V.T).todense()))))
    return pd.DataFrame(out, columns=["user", "ndcg", "precision", "ild"]).set_index("user")


def bootstrap_ci(d: np.ndarray, n: int = 10000, seed: int = 0) -> tuple[float, float]:
    rng = np.random.default_rng(seed)
    idx = rng.integers(0, len(d), (n, len(d)))
    means = d[idx].mean(axis=1)
    return float(np.percentile(means, 2.5)), float(np.percentile(means, 97.5))


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--data", type=Path, default=Path("data/bgg_subset"))
    ap.add_argument("--params", type=Path, default=Path("results_orig/best_params.json"))
    ap.add_argument("--out", type=Path, default=Path("results_ch5"))
    a = ap.parse_args()
    a.out.mkdir(parents=True, exist_ok=True)
    best = json.loads(a.params.read_text())
    ds = Dataset.load(a.data)
    split = holdout_split(ds.R, 0.2, ds.positive_threshold, n_eval_users=3000, seed=1)
    tr = ds.with_ratings(split.train)

    log("побудова моделей на навчальній вибірці")
    pop = PopularityRecommender().fit(tr)
    cb = ContentRecommender().fit(tr)
    knn = ItemKNNRecommender(**best["itemknn"]).fit(tr)
    als = ALSRecommender(**best["als"]).fit(tr)
    wh = WeightedHybrid(cb, als, knn, pop, **best["weighted_hybrid"]).fit(tr)
    rr = Reranker(tr, cb.X, lambdas=tuple(best["reranker"]["lambdas"]), beta=best["reranker"]["beta"])
    fns = {"popularity": pop.recommend, "itemknn": knn.recommend, "als": als.recommend,
           "weighted_hybrid": wh.recommend, "weighted_hybrid+rerank": lambda row, k: rr.recommend(wh, row, k)}

    res, means = {}, []
    for scen, cold in (("warm", None), ("cold3", 3)):
        for name, fn in fns.items():
            df = per_user(fn, ds, split, cb.X, cold)
            res[(scen, name)] = df
            means.append({"scenario": scen, "model": name, "users": len(df), **df.mean().to_dict()})
            log(f"  {scen} {name}: NDCG={df['ndcg'].mean():.4f} ILD={df['ild'].mean():.3f}")
    pd.DataFrame(means).to_csv(a.out / "reproduced_means.csv", index=False)

    rows = []
    pairs = [("weighted_hybrid", "als"), ("weighted_hybrid", "itemknn"), ("weighted_hybrid", "popularity"),
             ("als", "itemknn"), ("weighted_hybrid+rerank", "weighted_hybrid")]
    for scen in ("warm", "cold3"):
        for m1, m2 in pairs:
            for metric in ("ndcg", "ild"):
                if metric == "ild" and m1 != "weighted_hybrid+rerank":
                    continue
                x, y = res[(scen, m1)][metric], res[(scen, m2)][metric]
                d = (x - y).to_numpy()
                lo, hi = bootstrap_ci(d)
                w = stats.wilcoxon(x, y, zero_method="wilcox")
                rows.append({"scenario": scen, "model": m1, "baseline": m2, "metric": metric,
                             "mean_1": x.mean(), "mean_2": y.mean(), "diff": d.mean(),
                             "rel_diff_%": 100 * d.mean() / y.mean(), "ci_low": lo, "ci_high": hi,
                             "wilcoxon_p": w.pvalue, "better_users": int((d > 0).sum()),
                             "worse_users": int((d < 0).sum()), "users": len(d)})
                log(f"  {scen} {m1} vs {m2} {metric}: diff={d.mean():+.4f} CI=[{lo:+.4f}; {hi:+.4f}] p={w.pvalue:.2g}")
    pd.DataFrame(rows).to_csv(a.out / "significance.csv", index=False)

    # ---- NFR-03: повний перерахунок, як у сервісі (усі 7 моделей + переранжування) на всіх 4,2 млн оцінок
    p = default_params()
    for k, v in best.items():
        p[k] = {**p.get(k, {}), **v}
    times = []
    for rep in range(3):
        t0 = time.perf_counter(); reg = ModelRegistry(p).fit_all(ds); times.append(time.perf_counter() - t0)
        log(f"  повний перерахунок #{rep + 1}: {times[-1]:.1f} с")
    size_mb = len(pickle.dumps(reg, protocol=pickle.HIGHEST_PROTOCOL)) / 2 ** 20
    json.dump({"refit_s": times, "registry_mb": size_mb, "users": int(ds.n_users), "items": int(ds.n_items),
               "interactions": int(ds.R.nnz)}, open(a.out / "refit_bgg.json", "w"), indent=2)
    log("готово")


if __name__ == "__main__":
    main()
