"""Тести набору даних і методики офлайн-оцінювання (FR-29, NFR-16)."""
import numpy as np

from recommender.data import Dataset
from recommender.evaluation import evaluate, holdout_split, truncate_history
from recommender.models import ContentRecommender, PopularityRecommender

from conftest import make_dataset


def test_dataset_save_and_load_roundtrip(synthetic_ds, tmp_path):
    synthetic_ds.save(tmp_path / "ds")
    loaded = Dataset.load(tmp_path / "ds")
    assert (loaded.R != synthetic_ds.R).nnz == 0
    assert list(loaded.item_ids) == list(synthetic_ds.item_ids)
    assert set(loaded.blocks) == {"mechanic", "genre"}


def test_positives_use_threshold(synthetic_ds):
    P = synthetic_ds.positives()
    assert set(np.unique(P.data)) == {1.0}
    assert P.nnz == int((synthetic_ds.R.data >= 7).sum())


def test_split_is_reproducible_with_seed(synthetic_ds):
    a = holdout_split(synthetic_ds.R, seed=42, n_eval_users=None)
    b = holdout_split(synthetic_ds.R, seed=42, n_eval_users=None)
    assert (a.test != b.test).nnz == 0 and list(a.users) == list(b.users)


def test_truncate_history_keeps_n_interactions(synthetic_ds):
    row = truncate_history(synthetic_ds.R[0], 3, np.random.default_rng(0))
    assert row.nnz == 3 and set(row.indices) <= set(synthetic_ds.R[0].indices)


def test_evaluate_returns_metrics_in_valid_ranges():
    ds = make_dataset()
    split = holdout_split(ds.R, n_eval_users=None)
    train = ds.with_ratings(split.train)
    cb, pop = ContentRecommender().fit(train), PopularityRecommender().fit(train)
    res_cb = evaluate(lambda row, k: cb.recommend(row, k), train, split, cb.X, k=10)
    res_pop = evaluate(lambda row, k: pop.recommend(row, k), train, split, cb.X, k=10)
    for res in (res_cb, res_pop):
        for key in ("precision", "recall", "ndcg", "ild", "coverage"):
            assert 0.0 <= res[key] <= 1.0
        assert res["users"] > 0
    # на даних із двома групами смаків контентна модель точніша за популярність
    assert res_cb["ndcg"] > res_pop["ndcg"]


def test_evaluate_cold_start_scenario():
    ds = make_dataset()
    split = holdout_split(ds.R, n_eval_users=None)
    train = ds.with_ratings(split.train)
    cb = ContentRecommender().fit(train)
    res = evaluate(lambda row, k: cb.recommend(row, k), train, split, cb.X, k=10, cold_history=3)
    assert res["users"] > 0 and 0.0 <= res["ndcg"] <= 1.0
