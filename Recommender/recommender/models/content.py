from __future__ import annotations

import numpy as np
import scipy.sparse as sp

from ..data import Dataset
from ..features import build_item_features
from .base import Recommender


class ContentRecommender(Recommender):
    """Контентна фільтрація: профіль користувача (2.4) і косинусна міра (2.2)."""
    name = "content"

    def __init__(self, block_weights: dict | None = None) -> None:
        super().__init__()
        self.block_weights = block_weights

    def fit(self, ds: Dataset) -> "ContentRecommender":
        self.ds = ds
        self.X = build_item_features(ds, self.block_weights)        # n_items x d, рядки нормовані
        self.XT = self.X.T.tocsr()
        return self

    def profile(self, user_row: sp.csr_matrix) -> np.ndarray | None:
        if user_row.nnz == 0:
            return None
        r = user_row.data.astype(np.float64)
        w = r - r.mean()                       # центрування: ігри нижче середнього відштовхують профіль
        if np.allclose(w, 0):
            w = np.ones_like(r)
        p = np.asarray(self.XT[:, user_row.indices] @ w).ravel() / len(r)
        n = np.linalg.norm(p)
        return p / n if n > 0 else None

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        p = self.profile(user_row)
        if p is None:
            return np.zeros(self.ds.n_items)
        return np.asarray(self.X @ p).ravel()

    def similar(self, item: int, k: int = 10) -> np.ndarray:
        s = np.asarray(self.X @ self.X[item].T.toarray()).ravel()
        s[item] = -np.inf
        top = np.argpartition(-s, k)[:k]
        return top[np.argsort(-s[top])]

    def item_similarity(self, items: np.ndarray) -> np.ndarray:
        """Матриця косинусної схожості для набору ігор (для ILD і MMR)."""
        V = self.X[items]
        return np.asarray((V @ V.T).todense())

    def params(self) -> dict:
        return {"block_weights": self.block_weights or "default"}
