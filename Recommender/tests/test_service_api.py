"""Тести REST API і сервісу рекомендаційного модуля (FR-23, FR-25, FR-27, FR-37, NFR-01, NFR-05, NFR-10).

База даних платформи не потрібна: сервіс отримує реєстр, побудований на синтетичних даних.
"""
import time

import numpy as np
import pandas as pd
import pytest
from fastapi.testclient import TestClient

from recommender import api
from recommender.config import settings
from recommender.data import preference
from recommender.evaluation import holdout_split
from recommender.registry import ModelRegistry
from recommender.service import service

from conftest import make_dataset, small_params

ALL_MODELS = {"popularity", "content", "itemknn", "als", "weighted_hybrid", "switching_hybrid", "cascade_hybrid"}


@pytest.fixture
def client(registry, monkeypatch):
    monkeypatch.setattr(service, "registry", registry)
    monkeypatch.setattr(settings, "admin_token", "")
    return TestClient(api.app)          # без «with»: подія запуску (читання БД) не виконується


def ids(resp) -> list[int]:
    return [it["item_id"] for it in resp.json()["items"]]


def test_registry_builds_all_models(registry):
    assert set(registry.models) == ALL_MODELS
    assert registry.reranker is not None and registry.fitted_at is not None


def test_recommendations_default_model(client):
    r = client.get("/recommendations/0", params={"k": 5})
    assert r.status_code == 200
    body = r.json()
    assert body["model"] == "weighted_hybrid" and len(body["items"]) == 5
    assert [it["rank"] for it in body["items"]] == [1, 2, 3, 4, 5]
    assert body["elapsed_ms"] < 200                             # NFR-01 (на малому наборі даних)


def test_recommendations_exclude_history(client, registry):
    seen = {int(registry.ds.item_ids[i]) for i in registry.ds.R[0].indices}
    assert not seen & set(ids(client.get("/recommendations/0", params={"k": 10})))


@pytest.mark.parametrize("model", sorted(ALL_MODELS))
def test_every_model_can_be_selected(client, model):
    r = client.get("/recommendations/150", params={"k": 5, "model": model})
    assert r.status_code == 200 and r.json()["model"] == model and len(r.json()["items"]) == 5


def test_unknown_user_gets_cold_start_list(client):
    r = client.get("/recommendations/999999", params={"k": 5})
    assert r.status_code == 200 and len(r.json()["items"]) == 5


def test_players_constraint(client):
    # ігри з номерами 130-159 розраховані на 8 гравців, 100-129 - лише на 4
    got = ids(client.get("/recommendations/0", params={"k": 10, "players": 6}))
    assert got and all(i >= 130 for i in got)


def test_age_constraint(client):
    got = ids(client.get("/recommendations/150", params={"k": 10, "age": 10}))
    assert got and all(i >= 130 for i in got)                  # для 10 років підходять лише ігри 8+


@pytest.mark.parametrize("params", [{"k": 0}, {"k": 101}, {"players": 0}, {"age": 120}])
def test_invalid_parameters_return_422(client, params):
    assert client.get("/recommendations/0", params=params).status_code == 422


def test_unknown_model_returns_404(client):
    assert client.get("/recommendations/0", params={"model": "magic"}).status_code == 404


def test_recommendations_by_history(client):
    history = [{"item_id": i, "rating": 9} for i in (130, 131, 132, 133)]
    r = client.post("/recommendations", json={"history": history, "k": 5})
    got = ids(r)
    assert r.status_code == 200 and len(got) == 5
    assert not set(got) & {130, 131, 132, 133}
    assert np.mean([i >= 130 for i in got]) >= 0.8              # схожі на історію: друга група ігор


def test_similar(client):
    r = client.get("/similar/100", params={"k": 5})
    got = ids(r)
    assert r.status_code == 200 and 100 not in got and all(i < 130 for i in got)


def test_similar_unknown_game_returns_404(client):
    assert client.get("/similar/12345").status_code == 404


def test_popular(client):
    r = client.get("/popular", params={"k": 3})
    assert r.status_code == 200 and len(r.json()["items"]) == 3


def test_models_status(client, registry):
    body = client.get("/models").json()
    assert body["default"] == "weighted_hybrid"
    assert {m["name"] for m in body["models"]} == ALL_MODELS
    assert body["items"] == 60 and body["users"] == 200 and body["interactions"] == registry.ds.R.nnz


def test_health(client):
    assert client.get("/health").json() == {"status": "ok"}


@pytest.fixture
def refit_env(client, monkeypatch, tmp_path):
    """Перерахунок без бази даних: дані беруться з синтетичного набору з невеликою затримкою."""
    def slow_dataset():
        time.sleep(0.5)
        return make_dataset(seed=1)
    monkeypatch.setattr(service, "load_dataset", slow_dataset)
    monkeypatch.setattr(service, "load_params", staticmethod(small_params))
    monkeypatch.setattr(settings, "artifacts_dir", tmp_path)
    monkeypatch.setattr(settings, "admin_token", "secret")
    return client


def wait_refit(timeout=30.0):
    t0 = time.time()
    while service.refitting and time.time() - t0 < timeout:
        time.sleep(0.05)


def test_refit_requires_admin_token(refit_env):
    assert refit_env.post("/refit").status_code == 403
    assert refit_env.post("/refit", headers={"X-Admin-Token": "wrong"}).status_code == 403


def test_refit_in_background_keeps_serving_old_models(refit_env):
    old = service.registry
    r = refit_env.post("/refit", headers={"X-Admin-Token": "secret"})
    assert r.status_code == 202 and r.json()["started"] is True
    # під час перерахунку запити обслуговує попередня версія моделей
    assert service.refitting and service.registry is old
    assert refit_env.get("/recommendations/0", params={"k": 5}).status_code == 200
    # повторний запуск, поки перший не завершився, відхиляється
    assert refit_env.post("/refit", headers={"X-Admin-Token": "secret"}).json()["started"] is False
    wait_refit()
    assert not service.refitting and service.registry is not old
    assert service.last_refit_error is None


def test_refit_error_keeps_previous_models(refit_env, monkeypatch):
    def broken():
        raise RuntimeError("database is unavailable")
    monkeypatch.setattr(service, "load_dataset", broken)
    old = service.registry
    refit_env.post("/refit", headers={"X-Admin-Token": "secret"})
    wait_refit()
    assert service.registry is old and "database is unavailable" in service.last_refit_error


def test_preference_rating_has_priority_over_purchase():
    p = preference(pd.Series([4.0, np.nan, np.nan, np.nan]), pd.Series([1, 1, 0, 0]), pd.Series([0, 0, 1000, 0]))
    assert p[0] == 4          # покупка не робить погано оцінену гру позитивною
    assert p[1] == 7          # покупка без оцінки - поріг позитивної взаємодії
    assert p[2] == 6          # внесок переглядів обмежено зверху, нижче порогу
    assert p[3] == 0          # взаємодії немає


def test_holdout_split_moves_20_percent_of_long_histories(synthetic_ds):
    split = holdout_split(synthetic_ds.R, test_frac=0.2, n_eval_users=None)
    assert (split.train.nnz + split.test.nnz) == synthetic_ds.R.nnz
    assert split.train.multiply(split.test).nnz == 0            # вибірки не перетинаються
    assert all(split.test[u].nnz == 2 for u in range(5))       # 10 взаємодій -> 2 у тесті
