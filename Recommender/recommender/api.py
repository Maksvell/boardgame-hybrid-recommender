"""REST API рекомендаційного модуля (таблиця 3.1).

Запуск:  uvicorn recommender.api:app --port 8001
"""
from __future__ import annotations

import time
from contextlib import asynccontextmanager

import numpy as np
from fastapi import FastAPI, Header, HTTPException, Query
from pydantic import BaseModel, Field

from .config import settings
from .rerank import Constraints
from .service import service


@asynccontextmanager
async def lifespan(app: FastAPI):
    service.start()
    yield


app = FastAPI(title="Board games recommender", version="1.0.0", lifespan=lifespan)


class HistoryItem(BaseModel):
    item_id: int | str
    rating: float = Field(8.0, ge=1, le=10, description="оцінка за шкалою 1-10; покупка без оцінки = 7")


class HistoryRequest(BaseModel):
    history: list[HistoryItem]
    k: int = Field(10, ge=1, le=100)
    model: str | None = None
    players: int | None = None
    age: int | None = None


def _model(name: str | None):
    name = name or settings.default_model
    try:
        return name, service.registry.get(name)
    except KeyError:
        raise HTTPException(404, f"модель '{name}' не знайдено; доступні: {list(service.registry.models)}")


def _recommend(row, k: int, model: str | None, players: int | None, age: int | None, rerank: bool) -> dict:
    t0 = time.perf_counter()
    name, m = _model(model)
    cons = Constraints(players=players, age=age)
    if rerank and service.registry.reranker is not None:
        items = service.registry.reranker.recommend(m, row, k, cons)
    else:
        items = m.recommend(row, k, allowed=cons.mask(service.registry.ds))
    return {"model": name, "reranked": rerank, "items": service.describe(items),
            "elapsed_ms": round((time.perf_counter() - t0) * 1000, 2)}


@app.get("/recommendations/{user_id}")
def recommendations(user_id: str, k: int = Query(10, ge=1, le=100), model: str | None = None,
                    players: int | None = Query(None, ge=1, le=20), age: int | None = Query(None, ge=0, le=99),
                    rerank: bool = True):
    """Персональний список з k ігор для користувача з урахуванням обмежень (3.7)."""
    return _recommend(service.user_row(user_id), k, model, players, age, rerank)


@app.post("/recommendations")
def recommendations_by_history(req: HistoryRequest):
    """Рекомендації за переданою історією (для нового або неавторизованого користувача)."""
    row = service.row_from_history([(h.item_id, h.rating) for h in req.history])
    return _recommend(row, req.k, req.model, req.players, req.age, True)


@app.get("/similar/{item_id}")
def similar(item_id: str, k: int = Query(10, ge=1, le=100), model: str = "content"):
    """Ігри, схожі на задану (для сторінки товару)."""
    ds = service.registry.ds
    pos = {str(i): n for n, i in enumerate(ds.item_ids)}
    if item_id not in pos:
        raise HTTPException(404, "гру не знайдено")
    name, m = _model(model)
    try:
        items = m.similar(pos[item_id], k)
    except NotImplementedError as e:
        raise HTTPException(400, str(e))
    return {"model": name, "item": service.describe(np.array([pos[item_id]]))[0], "items": service.describe(items)}


@app.get("/popular")
def popular(k: int = Query(10, ge=1, le=100)):
    m = service.registry.get("popularity")
    items = np.argsort(-m.popularity)[:k]
    return {"model": "popularity", "items": service.describe(items)}


@app.get("/models")
def models():
    reg = service.registry
    return {"default": settings.default_model, "source": settings.source,
            "fitted_at": time.strftime("%Y-%m-%d %H:%M:%S", time.localtime(reg.fitted_at)) if reg.fitted_at else None,
            "refitting": service.refitting, "last_refit_error": service.last_refit_error,
            "models": [{"name": n, "params": m.params()} for n, m in reg.models.items()],
            "items": reg.ds.n_items, "users": reg.ds.n_users, "interactions": int(reg.ds.R.nnz)}


@app.post("/refit", status_code=202)
def refit(x_admin_token: str | None = Header(None)):
    """Перерахунок моделей на актуальних даних (лише для адміністратора)."""
    if settings.admin_token and x_admin_token != settings.admin_token:
        raise HTTPException(403, "недостатньо прав")
    started = service.refit_async()
    return {"started": started, "message": "перерахунок запущено" if started else "перерахунок уже виконується"}


@app.get("/health")
def health():
    return {"status": "ok" if service.registry is not None else "loading"}
