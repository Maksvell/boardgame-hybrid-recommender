"""Метрики якості з підрозділу 2.5."""
from __future__ import annotations

import numpy as np


def precision_at_k(rec: np.ndarray, relevant: set, k: int) -> float:
    return len([i for i in rec[:k] if i in relevant]) / k


def recall_at_k(rec: np.ndarray, relevant: set, k: int) -> float:
    return len([i for i in rec[:k] if i in relevant]) / len(relevant) if relevant else 0.0


def ndcg_at_k(rec: np.ndarray, relevant: set, k: int) -> float:
    gains = np.array([1.0 if i in relevant else 0.0 for i in rec[:k]])
    disc = 1.0 / np.log2(np.arange(2, len(gains) + 2))
    dcg = float((gains * disc).sum())
    ideal = disc[: min(len(relevant), k)].sum()
    return dcg / ideal if ideal > 0 else 0.0


def ild(rec: np.ndarray, sim_matrix: np.ndarray) -> float:
    """(2.15): середня попарна несхожість ігор у списку."""
    k = len(rec)
    if k < 2:
        return 0.0
    S = sim_matrix
    iu = np.triu_indices(k, 1)
    return float(np.mean(1.0 - S[iu]))


def novelty(rec: np.ndarray, item_pop: np.ndarray, n_users: int) -> float:
    """(2.16): середня самоінформація -log2(|U_i|/|U|)."""
    p = (item_pop[rec] + 1.0) / (n_users + 1.0)
    return float(np.mean(-np.log2(p)))
