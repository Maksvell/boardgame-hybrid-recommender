"""Спільні фікстури тестів: синтетичний набір даних і реєстр моделей на ньому."""
import numpy as np
import pandas as pd
import pytest
import scipy.sparse as sp

from recommender.data import Dataset
from recommender.registry import ModelRegistry, default_params


def make_dataset(seed: int = 0) -> Dataset:
    """200 користувачів, 60 ігор у двох групах: перша половина користувачів любить ігри 0-29, друга - 30-59."""
    rng = np.random.default_rng(seed)
    n_u, n_i = 200, 60
    rows, cols, vals = [], [], []
    for u in range(n_u):
        fav = np.arange(0, 30) if u < n_u // 2 else np.arange(30, 60)
        other = np.setdiff1d(np.arange(n_i), fav)
        for i in rng.choice(fav, 8, replace=False):
            rows.append(u); cols.append(i); vals.append(rng.uniform(7, 10))
        for i in rng.choice(other, 2, replace=False):
            rows.append(u); cols.append(i); vals.append(rng.uniform(2, 5))
    R = sp.csr_matrix((vals, (rows, cols)), shape=(n_u, n_i), dtype=np.float32)
    mech = np.zeros((n_i, 4), np.float32); mech[:30, 0] = 1; mech[30:, 1] = 1; mech[::7, 2] = 1
    genre = np.zeros((n_i, 2), np.float32); genre[:30, 0] = 1; genre[30:, 1] = 1
    items = pd.DataFrame({"item_id": np.arange(100, 100 + n_i), "name": [f"g{i}" for i in range(n_i)],
                          "description": ["dice war strategy" if i < 30 else "card party family" for i in range(n_i)],
                          "year": 2010, "weight": np.r_[np.full(30, 3.5), np.full(30, 1.5)], "rating": 7.0,
                          "min_players": 2, "max_players": np.r_[np.full(30, 4), np.full(30, 8)],
                          "play_time": 60, "age": np.r_[np.full(30, 14), np.full(30, 8)], "num_ratings": 10,
                          "is_active": True})
    return Dataset(items["item_id"].to_numpy(), np.arange(n_u), R, items,
                   {"mechanic": sp.csr_matrix(mech), "genre": sp.csr_matrix(genre)},
                   {"mechanic": ["a", "b", "c", "d"], "genre": ["x", "y"]})


def small_params() -> dict:
    p = default_params()
    p["als"] = {"factors": 8, "reg": 0.1, "alpha": 20.0, "iterations": 4}
    p["itemknn"] = {"k_neighbors": 20, "shrink": 5.0}
    return p


@pytest.fixture(scope="session")
def synthetic_ds() -> Dataset:
    return make_dataset()


@pytest.fixture(scope="session")
def registry(synthetic_ds) -> ModelRegistry:
    return ModelRegistry(small_params()).fit_all(synthetic_ds)
