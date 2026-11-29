"""Завантаження даних, побудова й збереження моделей для сервісу."""
from __future__ import annotations

import json
import logging
import pickle
import threading
import time
from pathlib import Path

import numpy as np
import scipy.sparse as sp

from .config import settings
from .data import Dataset, load_db
from .registry import ModelRegistry, default_params

log = logging.getLogger("uvicorn.error")


class RecommenderService:
    def __init__(self) -> None:
        self.registry: ModelRegistry | None = None
        self._lock = threading.Lock()
        self.refitting = False
        self.last_refit_error: str | None = None

    # ---------- дані та параметри ----------
    def load_dataset(self) -> Dataset:
        if settings.source == "db":
            return load_db(settings.database_url, settings.positive_threshold)
        return Dataset.load(settings.data_dir / "bgg_subset", settings.positive_threshold)

    @staticmethod
    def load_params() -> dict:
        p = default_params()
        f = settings.artifacts_dir / "best_params.json"
        if f.exists():
            best = json.loads(f.read_text(encoding="utf-8"))
            for k, v in best.items():
                p[k] = {**p.get(k, {}), **v}
        return p

    # ---------- побудова моделей ----------
    @staticmethod
    def cache_file():
        # кеш моделей окремий для кожного джерела даних, щоб не змішати моделі BGG і магазину
        return settings.artifacts_dir / f"registry_{settings.source}.pkl"

    def fit(self) -> ModelRegistry:
        ds = self.load_dataset()
        reg = ModelRegistry(self.load_params()).fit_all(ds)
        log.info("моделі побудовано: джерело %s, користувачів %d, ігор %d, взаємодій %d",
                 settings.source, ds.n_users, ds.n_items, ds.R.nnz)
        settings.artifacts_dir.mkdir(parents=True, exist_ok=True)
        with open(self.cache_file(), "wb") as f:
            pickle.dump(reg, f, protocol=pickle.HIGHEST_PROTOCOL)
        return reg

    def start(self) -> None:
        # дані магазину змінюються, тому в режимі db моделі завжди будуються заново під час запуску;
        # кеш використовується лише для статичного набору BoardGameGeek
        f = self.cache_file()
        if settings.source != "db" and f.exists():
            with open(f, "rb") as fh:
                self.registry = pickle.load(fh)
        else:
            self.registry = self.fit()

    def refit_async(self) -> bool:
        """Перерахунок у фоновому потоці; стара версія моделей обслуговує запити до заміни."""
        with self._lock:
            if self.refitting:
                return False
            self.refitting = True

        def job():
            try:
                self.registry = self.fit()
                self.last_refit_error = None
            except Exception as exc:  # стара версія моделей продовжує обслуговувати запити
                log.exception("перерахунок моделей завершився помилкою")
                self.last_refit_error = f"{type(exc).__name__}: {exc}"
            finally:
                self.refitting = False
        threading.Thread(target=job, daemon=True).start()
        return True

    # ---------- допоміжне ----------
    def user_row(self, user_id) -> sp.csr_matrix:
        reg = self.registry
        if getattr(self, "_uidx_for", None) is not reg:
            self._uidx = {str(u): k for k, u in enumerate(reg.ds.user_ids)}
            self._uidx_for = reg
        idx = self._uidx.get(str(user_id))
        if idx is None:
            return sp.csr_matrix((1, reg.ds.n_items), dtype=np.float32)
        return reg.ds.R[idx]

    def row_from_history(self, history: list[tuple]) -> sp.csr_matrix:
        ds = self.registry.ds
        pos = {str(i): k for k, i in enumerate(ds.item_ids)}
        cols, vals = [], []
        for item_id, rating in history:
            k = pos.get(str(item_id))
            if k is not None:
                cols.append(k); vals.append(float(rating))
        return sp.csr_matrix((vals, (np.zeros(len(cols), int), cols)), shape=(1, ds.n_items), dtype=np.float32)

    def describe(self, items: np.ndarray, scores: np.ndarray | None = None) -> list[dict]:
        it = self.registry.ds.items
        out = []
        for n, i in enumerate(items):
            row = it.iloc[int(i)]
            d = {"item_id": int(row["item_id"]) if str(row["item_id"]).isdigit() else row["item_id"],
                 "name": row["name"], "rank": n + 1}
            if scores is not None:
                d["score"] = round(float(scores[n]), 4)
            out.append(d)
        return out


service = RecommenderService()
