"""Готує підмножину набору BoardGameGeek для експериментів і сервісу.

Запуск:  python -m scripts.prepare_bgg --raw data --out data/bgg_subset
"""
import argparse
import time
from pathlib import Path

from recommender.data import load_bgg


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--raw", type=Path, default=Path("data"), help="папка з CSV-файлами Kaggle")
    ap.add_argument("--out", type=Path, default=Path("data/bgg_subset"))
    ap.add_argument("--items", type=int, default=3000)
    ap.add_argument("--min-user-ratings", type=int, default=10)
    ap.add_argument("--max-users", type=int, default=60000)
    a = ap.parse_args()
    t = time.time()
    ds = load_bgg(a.raw, a.items, a.min_user_ratings, a.max_users)
    ds.save(a.out)
    print(f"ігор: {ds.n_items}, користувачів: {ds.n_users}, оцінок: {ds.R.nnz}, "
          f"щільність: {ds.R.nnz / (ds.n_users * ds.n_items):.4f}, час: {time.time() - t:.0f} с")
    print({k: v.shape[1] for k, v in ds.blocks.items()})


if __name__ == "__main__":
    main()
