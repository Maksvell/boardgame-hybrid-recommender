"""Реєстр побудованих моделей (рисунок 3.3)."""
from __future__ import annotations

import time

from .data import Dataset
from .models import (ALSRecommender, CascadeHybrid, ContentRecommender, ItemKNNRecommender,
                     PopularityRecommender, SwitchingHybrid, WeightedHybrid)
from .rerank import Reranker


def default_params() -> dict:
    """Параметри, обрані за результатами експерименту (scripts/run_experiments.py)."""
    return {
        "content": {}, "itemknn": {"k_neighbors": 100, "shrink": 10.0},
        "als": {"factors": 64, "reg": 0.05, "alpha": 20.0, "iterations": 12},
        "weighted_hybrid": {"w_content": 0.05, "w_neighborhood": 0.5, "theta": 10.0, "theta_item": 5.0},
        "switching_hybrid": {"threshold": 5},
        "cascade_hybrid": {"n_candidates": 100, "second_weight": 0.6},
        "reranker": {"lambdas": (0.85, 0.05, 0.10), "beta": 0.8},
    }


class ModelRegistry:
    def __init__(self, params: dict | None = None) -> None:
        self.params = params or default_params()
        self.models: dict = {}
        self.reranker: Reranker | None = None
        self.fitted_at: float | None = None
        self.ds: Dataset | None = None

    def fit_all(self, ds: Dataset) -> "ModelRegistry":
        p = self.params
        pop = PopularityRecommender().fit(ds)
        cb = ContentRecommender(**p["content"]).fit(ds)
        knn = ItemKNNRecommender(**p["itemknn"]).fit(ds)
        als = ALSRecommender(**p["als"]).fit(ds)
        models = {m.name: m for m in (pop, cb, knn, als)}
        models["weighted_hybrid"] = WeightedHybrid(cb, als, knn, pop, **p["weighted_hybrid"]).fit(ds)
        models["switching_hybrid"] = SwitchingHybrid(cb, als, **p["switching_hybrid"]).fit(ds)
        models["cascade_hybrid"] = CascadeHybrid(cb, als, **p["cascade_hybrid"]).fit(ds)
        self.reranker = Reranker(ds, cb.X, **p["reranker"])
        # атомарна заміна: запити до моменту завершення обслуговують старі моделі
        self.models, self.ds, self.fitted_at = models, ds, time.time()
        return self

    def get(self, name: str):
        if name not in self.models:
            raise KeyError(name)
        return self.models[name]
