"""Офлайн-експеримент: поділ даних і обчислення метрик."""
from __future__ import annotations

import time
from dataclasses import dataclass

import numpy as np
import pandas as pd
import scipy.sparse as sp

from .data import Dataset
from .metrics import ild, ndcg_at_k, novelty, precision_at_k, recall_at_k


@dataclass
class Split:
    train: sp.csr_matrix
    test: sp.csr_matrix
    users: np.ndarray          # користувачі, на яких обчислюються метрики


def holdout_split(R: sp.csr_matrix, test_frac: float = 0.2, threshold: float = 7.0,
                  min_test_pos: int = 1, n_eval_users: int | None = 5000, seed: int = 42) -> Split:
    """Для кожного користувача частка test_frac оцінок переноситься в тестову вибірку."""
    rng = np.random.default_rng(seed)
    R = R.tocsr()
    tr_rows, tr_cols, tr_vals, te_rows, te_cols, te_vals = [], [], [], [], [], []
    for u in range(R.shape[0]):
        a, b = R.indptr[u], R.indptr[u + 1]
        idx, val = R.indices[a:b], R.data[a:b]
        n = len(idx)
        n_test = int(round(n * test_frac)) if n >= 5 else 0
        perm = rng.permutation(n)
        te, tr = perm[:n_test], perm[n_test:]
        tr_rows.append(np.full(len(tr), u)); tr_cols.append(idx[tr]); tr_vals.append(val[tr])
        te_rows.append(np.full(len(te), u)); te_cols.append(idx[te]); te_vals.append(val[te])
    cat = np.concatenate
    train = sp.csr_matrix((cat(tr_vals), (cat(tr_rows), cat(tr_cols))), shape=R.shape)
    test = sp.csr_matrix((cat(te_vals), (cat(te_rows), cat(te_cols))), shape=R.shape)
    pos_cnt = np.asarray((test >= threshold).sum(axis=1)).ravel()
    users = np.where(pos_cnt >= min_test_pos)[0]
    if n_eval_users and len(users) > n_eval_users:
        users = np.sort(rng.choice(users, n_eval_users, replace=False))
    return Split(train, test, users)


def truncate_history(row: sp.csr_matrix, n_keep: int, rng: np.random.Generator) -> sp.csr_matrix:
    """Імітація холодного старту: у користувача лишається n_keep випадкових взаємодій."""
    if row.nnz <= n_keep:
        return row
    keep = np.sort(rng.choice(row.nnz, n_keep, replace=False))
    return sp.csr_matrix((row.data[keep], (np.zeros(n_keep, int), row.indices[keep])), shape=row.shape)


def evaluate(recommend_fn, ds: Dataset, split: Split, item_vectors: sp.csr_matrix, k: int = 10,
             cold_history: int | None = None, seed: int = 42) -> dict:
    """recommend_fn(user_row, k) -> масив номерів ігор. Повертає середні метрики."""
    rng = np.random.default_rng(seed)
    item_pop = np.asarray((split.train > 0).sum(axis=0)).ravel()
    P, R, N, D, NV = [], [], [], [], []
    seen_items = set()
    t0 = time.perf_counter()
    for u in split.users:
        row = split.train[u]
        if cold_history is not None:
            row = truncate_history(row, cold_history, rng)
        rel = set(split.test[u].indices[split.test[u].data >= ds.positive_threshold])
        if not rel:
            continue
        rec = np.asarray(recommend_fn(row, k))
        if len(rec) == 0:
            continue
        P.append(precision_at_k(rec, rel, k)); R.append(recall_at_k(rec, rel, k)); N.append(ndcg_at_k(rec, rel, k))
        V = item_vectors[rec]
        D.append(ild(rec, np.asarray((V @ V.T).todense())))
        NV.append(novelty(rec, item_pop, split.train.shape[0]))
        seen_items.update(rec.tolist())
    dt = (time.perf_counter() - t0) / max(len(P), 1) * 1000
    return {"precision": np.mean(P), "recall": np.mean(R), "ndcg": np.mean(N), "ild": np.mean(D),
            "novelty": np.mean(NV), "coverage": len(seen_items) / ds.n_items, "users": len(P), "ms_per_user": dt}


def results_table(rows: list[dict]) -> pd.DataFrame:
    return pd.DataFrame(rows).set_index("model")
