from __future__ import annotations

import numpy as np
import scipy.sparse as sp

from ..data import Dataset
from .base import Recommender


class PopularityRecommender(Recommender):
    """Ігри з найбільшою кількістю позитивних взаємодій. Нижня межа якості та резервна модель."""
    name = "popularity"

    def fit(self, ds: Dataset) -> "PopularityRecommender":
        self.ds = ds
        pos = np.asarray(ds.positives().sum(axis=0)).ravel()
        self.popularity = np.log1p(pos)
        return self

    def score(self, user_row: sp.csr_matrix) -> np.ndarray:
        return self.popularity.copy()
