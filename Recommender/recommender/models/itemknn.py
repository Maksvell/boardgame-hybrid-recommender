from __future__ import annotations

import numpy as np
import scipy.sparse as sp
from sklearn.preprocessing import normalize

from ..data import Dataset
from .base import Recommender


class ItemKNNRecommender(Recommender):
    """Колаборативна фільтрація за схожістю ігор (2.5). Схожість - косинусна міра стовпців
    бінарної матриці позитивних взаємодій; для кожної гри зберігається k_neighbors сусідів."""
    name = "itemknn"

    def __init__(self, k_neighbors: int = 100, shrink: float = 10.0) -> None:
        super().__init__()
        self.k_neighbors, self.shrink = k_neighbors, shrink

    def fit(self, ds: Dataset) -> "ItemKNNRecommender":
        self.ds = ds
        P = ds.positives().tocsc()
        cnt = np.asarray(P.sum(axis=0)).ravel()
        Pn = normalize(P, axis=0)
        S = (Pn.T @ Pn).tocsr()                                       # n_items x n_items
        S.setdiag(0)
        S.eliminate_zeros()
        co = (P.T @ P).tocsr()                                        # кількість спільних оцінювачів
        co.setdiag(0)
        co.eliminate_zeros()
        # стягування схожості при малій кількості спільних оцінювачів: s_ij * n_ij / (n_ij + shrink)
        shr = co.copy(); shr.data = shr.data / (shr.data + self.shrink)
        S = S.multiply(shr).tocsr()
        # залишаємо top-k сусідів у кожному рядку
        rows, cols, vals = [], [], []
        for i in range(S.shape[0]):
            a, b = S.indptr[i], S.indptr[i + 1]
            if b == a:
                continue
            idx, v = S.indices[a:b], S.data[a:b]
            if len(v) > self.k_neighbors:
                sel = np.argpartition(-v, self.k_neighbors)[: self.k_neighbors]
                idx, v = idx[sel], v[sel]
            rows.append(np.full(len(idx), i)); cols.append(idx); vals.append(v)
        self.S = sp.csr_matrix((np.concatenate(vals), (np.concatenate(rows), np.concatenate(cols))),
                               shape=S.shape, dtype=np.float32)
        self.item_count = cnt
        return self

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        pos = user_row.indices[user_row.data >= self.ds.positive_threshold]
        if len(pos) == 0:
            return np.zeros(self.ds.n_items)
        return np.asarray(self.S[pos].sum(axis=0)).ravel()

    def similar(self, item: int, k: int = 10) -> np.ndarray:
        row = self.S[item].toarray().ravel()
        top = np.argpartition(-row, k)[:k]
        return top[np.argsort(-row[top])]

    def params(self) -> dict:
        return {"k_neighbors": self.k_neighbors, "shrink": self.shrink}
