from __future__ import annotations

import numpy as np
import scipy.sparse as sp

from ..data import Dataset
from .base import Recommender


class ALSRecommender(Recommender):
    """Матрична факторизація для неявного відгуку (Hu, Koren, Volinsky, 2008), метод ALS.

    Перевага p_ui = 1 для позитивних взаємодій, довіра c_ui = 1 + alpha * w_ui, де w_ui зростає з оцінкою.
    Мінімізується  sum c_ui (p_ui - x_u^T y_i)^2 + reg (||x_u||^2 + ||y_i||^2)  почерговим розв'язанням
    лінійних систем для векторів користувачів і ігор (формули 2.6-2.7)."""
    name = "als"

    def __init__(self, factors: int = 64, reg: float = 0.05, alpha: float = 20.0,
                 iterations: int = 12, seed: int = 42, verbose: bool = False) -> None:
        super().__init__()
        self.factors, self.reg, self.alpha, self.iterations = factors, reg, alpha, iterations
        self.seed, self.verbose = seed, verbose

    # c_ui - 1 для позитивних взаємодій
    def _confidence(self, R: sp.csr_matrix, t: float) -> sp.csr_matrix:
        C = R.copy().astype(np.float64)
        C.data = np.where(C.data >= t, self.alpha * (C.data - t + 1.0) / (10.0 - t + 1.0), 0.0)
        C.eliminate_zeros()
        return C.tocsr()

    @staticmethod
    def _solve_side(Cm: sp.csr_matrix, Y: np.ndarray, reg: float) -> np.ndarray:
        """Для кожного рядка Cm розв'язує (Y^T Y + Y_u^T (C_u - I) Y_u + reg I) x = Y_u^T C_u p_u."""
        f = Y.shape[1]
        YtY = Y.T @ Y + reg * np.eye(f)
        X = np.zeros((Cm.shape[0], f))
        indptr, indices, data = Cm.indptr, Cm.indices, Cm.data
        for u in range(Cm.shape[0]):
            a, b = indptr[u], indptr[u + 1]
            if a == b:
                continue
            idx, c = indices[a:b], data[a:b]          # c = c_ui - 1
            Yu = Y[idx]
            A = YtY + (Yu.T * c) @ Yu
            rhs = Yu.T @ (c + 1.0)
            X[u] = np.linalg.solve(A, rhs)
        return X

    def fit(self, ds: Dataset) -> "ALSRecommender":
        self.ds = ds
        C = self._confidence(ds.R, ds.positive_threshold)
        CT = C.T.tocsr()
        rng = np.random.default_rng(self.seed)
        self.item_factors = rng.normal(0, 0.01, (ds.n_items, self.factors))
        self.user_factors = rng.normal(0, 0.01, (ds.n_users, self.factors))
        for it in range(self.iterations):
            self.user_factors = self._solve_side(C, self.item_factors, self.reg)
            self.item_factors = self._solve_side(CT, self.user_factors, self.reg)
            if self.verbose:
                print(f"  ALS ітерація {it + 1}/{self.iterations}")
        self._YtY = self.item_factors.T @ self.item_factors + self.reg * np.eye(self.factors)
        return self

    def user_vector(self, user_row: sp.csr_matrix) -> np.ndarray | None:
        """Вектор користувача за його взаємодіями (fold-in) - працює й для нових користувачів."""
        C = self._confidence(user_row, self.ds.positive_threshold)
        if C.nnz == 0:
            return None
        Yu = self.item_factors[C.indices]
        A = self._YtY + (Yu.T * C.data) @ Yu
        return np.linalg.solve(A, Yu.T @ (C.data + 1.0))

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        x = self.user_vector(user_row)
        if x is None:
            return np.zeros(self.ds.n_items)
        return self.item_factors @ x

    def similar(self, item: int, k: int = 10) -> np.ndarray:
        Y = self.item_factors / (np.linalg.norm(self.item_factors, axis=1, keepdims=True) + 1e-12)
        s = Y @ Y[item]
        s[item] = -np.inf
        top = np.argpartition(-s, k)[:k]
        return top[np.argsort(-s[top])]

    def params(self) -> dict:
        return {"factors": self.factors, "reg": self.reg, "alpha": self.alpha, "iterations": self.iterations}
