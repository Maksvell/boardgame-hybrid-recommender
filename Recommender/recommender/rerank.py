"""Фільтрація за обмеженнями (3.7), корисність (3.6) і жадібне MMR-переранжування (2.12)."""
from __future__ import annotations

from dataclasses import dataclass

import numpy as np
import scipy.sparse as sp

from .data import Dataset
from .models.base import Recommender, minmax


@dataclass
class Constraints:
    players: int | None = None
    age: int | None = None
    only_active: bool = True

    def mask(self, ds: Dataset) -> np.ndarray:
        it = ds.items
        m = np.ones(ds.n_items, dtype=bool)
        if self.only_active and "is_active" in it:
            m &= it["is_active"].fillna(True).to_numpy(bool)
        if self.players:
            m &= (it["min_players"].to_numpy() <= self.players) & (it["max_players"].to_numpy() >= self.players)
        if self.age is not None:
            m &= it["age"].fillna(0).to_numpy() <= self.age
        return m


class Reranker:
    """F(u,i) = l1*s_hyb + l2*R(i) + l3*novelty(i), потім MMR з параметром beta."""

    def __init__(self, ds: Dataset, item_vectors: sp.csr_matrix, lambdas=(1.0, 0.0, 0.0),
                 beta: float = 1.0, n_candidates: int = 100) -> None:
        self.ds, self.X = ds, item_vectors
        self.lambdas, self.beta, self.n_candidates = lambdas, beta, n_candidates
        rating = ds.items["rating"].fillna(ds.items["rating"].mean()).to_numpy(float)
        self.rating_n = minmax(rating)
        pop = np.asarray((ds.R > 0).sum(axis=0)).ravel() + 1.0
        self.novelty_n = minmax(-np.log2(pop / (ds.n_users + 1)))

    def recommend(self, model: Recommender, user_row: sp.csr_matrix, k: int = 10,
                  constraints: Constraints | None = None) -> np.ndarray:
        l1, l2, l3 = self.lambdas
        s = minmax(model.score(user_row))
        F = l1 * s + l2 * self.rating_n + l3 * self.novelty_n
        F[user_row.indices] = -np.inf
        if constraints is not None:
            F[~constraints.mask(self.ds)] = -np.inf
        n = min(max(self.n_candidates, k), int(np.isfinite(F).sum()))
        if n == 0:
            return np.array([], dtype=int)
        cand = np.argpartition(-F, n - 1)[:n]
        cand = cand[np.argsort(-F[cand])]
        if self.beta >= 1.0:
            return cand[:k]
        V = self.X[cand]
        sim = np.asarray((V @ V.T).todense())
        f = minmax(F[cand])
        chosen, max_sim = [], np.zeros(len(cand))
        free = np.ones(len(cand), dtype=bool)
        for _ in range(min(k, len(cand))):
            mmr = self.beta * f - (1 - self.beta) * max_sim
            mmr[~free] = -np.inf
            j = int(np.argmax(mmr))
            chosen.append(j); free[j] = False
            max_sim = np.maximum(max_sim, sim[j])
        return cand[chosen]
