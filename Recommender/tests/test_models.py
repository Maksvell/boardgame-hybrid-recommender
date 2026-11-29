"""Модульні тести на синтетичних даних (запуск: python -m pytest -q)."""
import numpy as np
import pandas as pd
import pytest
import scipy.sparse as sp

from recommender.data import Dataset, preference
from recommender.metrics import ild, ndcg_at_k, novelty, precision_at_k, recall_at_k
from recommender.models import (ALSRecommender, CascadeHybrid, ContentRecommender, ItemKNNRecommender,
                                PopularityRecommender, SwitchingHybrid, WeightedHybrid, minmax, zscore)
from recommender.rerank import Constraints, Reranker


@pytest.fixture(scope="module")
def ds():
    rng = np.random.default_rng(0)
    n_u, n_i = 200, 60
    # дві групи ігор: користувачі першої половини люблять ігри 0-29, другої - 30-59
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


def group_hit(model, ds, u, k=10):
    rec = model.recommend(ds.R[u], k)
    return np.mean(rec < 30) if u < ds.n_users // 2 else np.mean(rec >= 30)


@pytest.mark.parametrize("cls", [ContentRecommender, ItemKNNRecommender, ALSRecommender])
def test_models_learn_groups(ds, cls):
    m = cls().fit(ds)
    assert np.mean([group_hit(m, ds, u) for u in (0, 5, 150, 190)]) > 0.8


def test_recommend_excludes_seen(ds):
    m = ALSRecommender(factors=8, iterations=5).fit(ds)
    rec = m.recommend(ds.R[3], 10)
    assert not set(rec) & set(ds.R[3].indices)


def test_hybrids_and_new_user(ds):
    cb, als, knn, pop = ContentRecommender().fit(ds), ALSRecommender(8, iterations=5).fit(ds), \
        ItemKNNRecommender().fit(ds), PopularityRecommender().fit(ds)
    empty = sp.csr_matrix((1, ds.n_items), dtype=np.float32)
    for h in (WeightedHybrid(cb, als, knn, pop), SwitchingHybrid(cb, als, 3), CascadeHybrid(cb, als, 20)):
        h.fit(ds)
        assert len(h.recommend(empty, 5)) == 5             # новий користувач без історії
        assert group_hit(h, ds, 2) > 0.7


def test_weighted_adaptive_weight(ds):
    h = WeightedHybrid(None, None, None, PopularityRecommender(), theta=5).fit(ds)
    assert h.g(0) == 1.0 and abs(h.g(5) - 0.5) < 1e-9 and h.g(100) < 0.05


def test_constraints_and_rerank(ds):
    cb = ContentRecommender().fit(ds)
    als = ALSRecommender(8, iterations=5).fit(ds)
    rr = Reranker(ds, cb.X, beta=0.5)
    rec = rr.recommend(als, ds.R[0], 10, Constraints(players=6))
    assert len(rec) > 0 and all(ds.items.loc[i, "max_players"] >= 6 for i in rec)
    rec = rr.recommend(als, ds.R[0], 10, Constraints(age=10))
    assert all(ds.items.loc[i, "age"] <= 10 for i in rec)


def test_metrics():
    rec, rel = np.array([1, 2, 3, 4]), {2, 4, 9}
    assert precision_at_k(rec, rel, 4) == 0.5
    assert abs(recall_at_k(rec, rel, 4) - 2 / 3) < 1e-9
    assert 0 < ndcg_at_k(rec, rel, 4) < 1
    assert ndcg_at_k(np.array([2, 4, 9]), rel, 3) == pytest.approx(1.0)
    assert ild(np.array([0, 1]), np.array([[1, 0.2], [0.2, 1]])) == pytest.approx(0.8)
    assert novelty(np.array([0]), np.array([1.0]), 3) == pytest.approx(1.0)   # (1+1)/(3+1) = 1/2


def test_normalization_and_preference():
    assert minmax(np.array([2, 4, 6])).tolist() == [0, 0.5, 1]
    assert abs(zscore(np.array([1.0, 2, 3])).mean()) < 1e-12
    p = preference(pd.Series([8.0, np.nan, np.nan]), pd.Series([0, 1, 0]), pd.Series([0, 0, 3]))
    assert p[0] == 8 and p[1] == 7 and 3 < p[2] < 7
