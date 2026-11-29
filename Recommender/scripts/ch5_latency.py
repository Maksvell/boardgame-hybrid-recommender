"""Розділ 5: час відповіді REST API модуля (NFR-01), робота під навантаженням і під час перерахунку (NFR-05).

Запускає справжній сервіс (uvicorn, один процес) на заданому наборі даних і надсилає HTTP-запити.
Запуск:  python -m scripts.ch5_latency --data-dir data/platform_sim --name platform --out results_ch5
"""
from __future__ import annotations

import argparse
import asyncio
import json
import os
import shutil
import subprocess
import sys
import tempfile
import time
from pathlib import Path
from urllib.parse import quote

import httpx
import numpy as np

from recommender.data import Dataset

PORT = 8017
URL = f"http://127.0.0.1:{PORT}"
MODELS = ["popularity", "content", "itemknn", "als", "weighted_hybrid", "switching_hybrid", "cascade_hybrid"]


def stats(lat: list[float]) -> dict:
    a = np.asarray(lat)
    return {"n": len(a), "mean": float(a.mean()), "p50": float(np.percentile(a, 50)),
            "p95": float(np.percentile(a, 95)), "p99": float(np.percentile(a, 99)), "max": float(a.max())}


def seq(client: httpx.Client, paths: list[str], method="GET", body=None) -> tuple[dict, dict]:
    cl, srv = [], []
    for p in paths:
        t0 = time.perf_counter()
        r = client.request(method, URL + p, json=body)
        cl.append((time.perf_counter() - t0) * 1000)
        r.raise_for_status()
        if "elapsed_ms" in r.json():
            srv.append(r.json()["elapsed_ms"])
    return stats(cl), (stats(srv) if srv else {})


async def concurrent(paths: list[str], workers: int) -> dict:
    lat, errors = [], 0
    q: asyncio.Queue = asyncio.Queue()
    for p in paths:
        q.put_nowait(p)

    async def worker(client):
        nonlocal errors
        while not q.empty():
            p = q.get_nowait()
            t0 = time.perf_counter()
            try:
                r = await client.get(URL + p)
                r.raise_for_status()
            except Exception:
                errors += 1
            lat.append((time.perf_counter() - t0) * 1000)

    t0 = time.perf_counter()
    async with httpx.AsyncClient(timeout=30, limits=httpx.Limits(max_connections=workers)) as c:
        await asyncio.gather(*(worker(c) for _ in range(workers)))
    dt = time.perf_counter() - t0
    return {**stats(lat), "workers": workers, "rps": len(paths) / dt, "errors": errors}


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--data-dir", type=Path, required=True, help="папка, що містить bgg_subset/")
    ap.add_argument("--name", required=True)
    ap.add_argument("--params", type=Path, default=Path("results_orig/best_params.json"))
    ap.add_argument("--out", type=Path, default=Path("results_ch5"))
    a = ap.parse_args()
    a.out.mkdir(parents=True, exist_ok=True)
    art = Path(tempfile.mkdtemp())
    shutil.copy(a.params, art / "best_params.json")
    env = {**os.environ, "REC_SOURCE": "bgg", "REC_DATA_DIR": str(a.data_dir.resolve()),
           "REC_ARTIFACTS_DIR": str(art), "REC_ADMIN_TOKEN": "bench"}
    t_start = time.perf_counter()
    proc = subprocess.Popen([sys.executable, "-m", "uvicorn", "recommender.api:app", "--port", str(PORT),
                             "--log-level", "warning"], env=env)
    res = {"dataset": a.name}
    try:
        with httpx.Client(timeout=60) as c:
            while True:
                try:
                    if c.get(URL + "/health").json()["status"] == "ok":
                        break
                except Exception:
                    pass
                time.sleep(0.5)
            res["startup_s"] = time.perf_counter() - t_start      # завантаження даних + побудова всіх моделей
            info = c.get(URL + "/models").json()
            res["users"], res["items"], res["interactions"] = info["users"], info["items"], info["interactions"]
            ds = Dataset.load(a.data_dir / "bgg_subset")
            rng = np.random.default_rng(7)
            users = [quote(str(u), safe="") for u in rng.choice(ds.user_ids, 1000, replace=False)]
            items = [str(i) for i in rng.choice(ds.item_ids, 200, replace=False)]
            for p in users[:50]:                                   # прогрів
                c.get(URL + f"/recommendations/{p}")

            res["default"] = dict(zip(("client", "server"), seq(c, [f"/recommendations/{u}" for u in users])))
            res["models"] = {}
            for m in MODELS:
                cl, sv = seq(c, [f"/recommendations/{u}?model={m}&rerank=false" for u in users[:200]])
                res["models"][m] = {"client": cl, "server": sv}
            cl, sv = seq(c, [f"/recommendations/{u}?players=4&age=12" for u in users[:200]])
            res["constraints"] = {"client": cl, "server": sv}
            hist = {"history": [{"item_id": int(i), "rating": 9} for i in items[:3]], "k": 10}
            cl, sv = seq(c, ["/recommendations"] * 200, "POST", hist)
            res["by_history"] = {"client": cl, "server": sv}
            res["similar"] = {"client": seq(c, [f"/similar/{i}" for i in items])[0]}

            paths = [f"/recommendations/{u}" for u in users] * 2
            res["load"] = [asyncio.run(concurrent(paths, w)) for w in (1, 8, 32)]

            # NFR-05: запити під час фонового перерахунку
            t0 = time.perf_counter()
            r = c.post(URL + "/refit", headers={"X-Admin-Token": "bench"})
            assert r.status_code == 202 and r.json()["started"]
            lat, errors, k = [], 0, 0
            while True:
                st = c.get(URL + "/models").json()
                if not st["refitting"]:
                    break
                t1 = time.perf_counter()
                try:
                    c.get(URL + f"/recommendations/{users[k % len(users)]}").raise_for_status()
                except Exception:
                    errors += 1
                lat.append((time.perf_counter() - t1) * 1000); k += 1
            res["refit_s"] = time.perf_counter() - t0
            res["during_refit"] = {**stats(lat), "errors": errors}
            res["refit_error"] = st["last_refit_error"]
    finally:
        proc.terminate(); proc.wait()
    json.dump(res, open(a.out / f"latency_{a.name}.json", "w"), indent=2, ensure_ascii=False)
    print(json.dumps({k: v for k, v in res.items() if k in ("startup_s", "refit_s", "users", "items")}, ensure_ascii=False))
    print("default", res["default"]["client"])
    print("load", res["load"])
    print("during refit", res["during_refit"])


if __name__ == "__main__":
    main()
