"""Спільний інтерфейс моделей (шаблон «Стратегія», рисунок 3.3)."""
from __future__ import annotations

from abc import ABC, abstractmethod

import numpy as np
import scipy.sparse as sp

from ..data import Dataset


class Recommender(ABC):
    name: str = "base"

    def __init__(self) -> None:
        self.ds: Dataset | None = None

    @abstractmethod
    def fit(self, ds: Dataset) -> "Recommender":
        """Будує модель за навчальною матрицею ds.R."""

    @abstractmethod
    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        """Оцінки релевантності всіх ігор для користувача, заданого рядком своїх взаємодій (1 x n_items).
        Робота з рядком, а не з номером користувача, дозволяє обслуговувати нових користувачів."""

    def recommend(self, user_row: sp.csr_matrix, k: int = 10, exclude_seen: bool = True,
                  allowed: np.ndarray | None = None) -> np.ndarray:
        s = self.score(user_row).astype(np.float64)
        if exclude_seen:
            s[user_row.indices] = -np.inf
        if allowed is not None:
            s[~allowed] = -np.inf
        k = min(k, int(np.isfinite(s).sum()))
        top = np.argpartition(-s, k - 1)[:k] if k > 0 else np.array([], int)
        return top[np.argsort(-s[top])]

    def similar(self, item: int, k: int = 10) -> np.ndarray:
        raise NotImplementedError(f"{self.name} не підтримує пошук схожих ігор")

    def params(self) -> dict:
        return {}


def minmax(x: np.ndarray) -> np.ndarray:
    """Мінімаксне нормування оцінок, формула (2.9)."""
    x = np.asarray(x, dtype=np.float64)
    finite = np.isfinite(x)
    if not finite.any():
        return np.zeros_like(x)
    lo, hi = x[finite].min(), x[finite].max()
    out = np.zeros_like(x) if hi - lo < 1e-12 else (x - lo) / (hi - lo)
    out[~finite] = 0.0
    return out


def zscore(x: np.ndarray) -> np.ndarray:
    """Стандартизація оцінок моделі для одного користувача: (s - mean) / std."""
    x = np.asarray(x, dtype=np.float64)
    sd = x.std()
    return (x - x.mean()) / sd if sd > 1e-12 else np.zeros_like(x)
