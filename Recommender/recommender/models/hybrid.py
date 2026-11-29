from __future__ import annotations

import numpy as np
import scipy.sparse as sp

from ..data import Dataset
from .base import Recommender, minmax, zscore


class HybridRecommender(Recommender):
    """Спільна основа гібридних моделей: контентна та колаборативна складові."""

    def __init__(self, content: Recommender, collaborative: Recommender, fit_components: bool = False) -> None:
        super().__init__()
        self.content, self.collaborative = content, collaborative
        self.fit_components = fit_components

    def fit(self, ds: Dataset) -> "HybridRecommender":
        self.ds = ds
        if self.fit_components:
            self.content.fit(ds)
            self.collaborative.fit(ds)
        return self

    @staticmethod
    def history_size(user_row: sp.csr_matrix) -> int:
        return int(user_row.nnz)

    def similar(self, item: int, k: int = 10) -> np.ndarray:
        return self.content.similar(item, k)


class WeightedHybrid(HybridRecommender):
    """Зважена схема (3.4) зі стандартизацією (3.3) та адаптивними вагами (3.5):

    s_ui = w(i) * z(s_cb) + (1 - w(i)) * [(1 - g(u)) * cf_ui + g(u) * z(s_pop)],
    cf_ui = (1 - w_nb) * z(s_als) + w_nb * z(s_knn),
    g(u) = theta / (theta + |I_u|),          w(i) = w_cb + (1 - w_cb) * theta_item / (theta_item + |U_i|).

    За короткої історії користувача вага переходить до популярності (холодний старт користувача),
    для гри з малою кількістю взаємодій - до контентної оцінки (холодний старт гри)."""
    name = "weighted_hybrid"

    def __init__(self, content, collaborative, neighborhood: Recommender | None = None,
                 popularity: Recommender | None = None, w_content: float = 0.1, w_neighborhood: float = 0.3,
                 theta: float = 5.0, theta_item: float = 5.0, **kw) -> None:
        super().__init__(content, collaborative, **kw)
        self.neighborhood, self.popularity = neighborhood, popularity
        self.w_content, self.w_neighborhood = w_content, w_neighborhood
        self.theta, self.theta_item = theta, theta_item

    def fit(self, ds: Dataset) -> "WeightedHybrid":
        super().fit(ds)
        n_i = np.asarray((ds.R > 0).sum(axis=0)).ravel()
        t = self.theta_item
        self.item_w = self.w_content + (1 - self.w_content) * (t / (t + n_i) if t > 0 else 0.0)
        return self

    def g(self, n: int) -> float:
        if self.popularity is None or self.theta <= 0:
            return 0.0
        return self.theta / (self.theta + n)

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        n = self.history_size(user_row)
        cf = zscore(self.collaborative.score(user_row))
        if self.neighborhood is not None and self.w_neighborhood > 0:
            cf = (1 - self.w_neighborhood) * cf + self.w_neighborhood * zscore(self.neighborhood.score(user_row))
        g = self.g(n)
        if g > 0:
            cf = (1 - g) * cf + g * zscore(self.popularity.score(user_row))
        w = self.item_w
        return w * zscore(self.content.score(user_row)) + (1 - w) * cf

    def params(self) -> dict:
        return {"w_content": self.w_content, "w_neighborhood": self.w_neighborhood,
                "theta": self.theta, "theta_item": self.theta_item}


class SwitchingHybrid(HybridRecommender):
    """Перемикальна схема (2.10): контентна модель, доки історія коротша за поріг."""
    name = "switching_hybrid"

    def __init__(self, content, collaborative, threshold: int = 5, **kw) -> None:
        super().__init__(content, collaborative, **kw)
        self.threshold = threshold

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        if self.history_size(user_row) < self.threshold:
            return self.content.score(user_row)
        return self.collaborative.score(user_row)

    def params(self) -> dict:
        return {"threshold": self.threshold}


class CascadeHybrid(HybridRecommender):
    """Каскадна схема (рисунок 2.1, в): колаборативна модель відбирає n_candidates ігор,
    потім кандидати переранжовуються комбінацією з переважною вагою контентної оцінки."""
    name = "cascade_hybrid"

    def __init__(self, content, collaborative, n_candidates: int = 100, second_weight: float = 0.6, **kw) -> None:
        super().__init__(content, collaborative, **kw)
        self.n_candidates, self.second_weight = n_candidates, second_weight

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        cf = self.collaborative.score(user_row).astype(np.float64)
        cb = self.content.score(user_row)
        if not np.any(cf):                       # для користувача без позитивних взаємодій - лише контент
            return cb
        cf_masked = cf.copy()
        cf_masked[user_row.indices] = -np.inf
        n = min(self.n_candidates, self.ds.n_items - 1)
        cand = np.argpartition(-cf_masked, n)[:n]
        out = np.full(self.ds.n_items, -1.0)
        w = self.second_weight
        out[cand] = w * minmax(cb[cand]) + (1 - w) * minmax(cf[cand])
        return out

    def params(self) -> dict:
        return {"n_candidates": self.n_candidates, "second_weight": self.second_weight}
