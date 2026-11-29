"""Побудова вектора ознак гри за формулою (3.2)."""
from __future__ import annotations

import numpy as np
import scipy.sparse as sp
from sklearn.feature_extraction.text import TfidfTransformer, TfidfVectorizer
from sklearn.preprocessing import normalize

from .data import Dataset

NUMERIC = ["weight", "min_players", "max_players", "play_time", "age", "year"]

DEFAULT_BLOCK_WEIGHTS = {"genre": 1.0, "category": 0.6, "theme": 0.8, "mechanic": 1.2,
                         "numeric": 1.0, "text": 1.0}


def numeric_block(ds: Dataset) -> sp.csr_matrix:
    X = ds.items[NUMERIC].astype(float).copy()
    X["play_time"] = np.log1p(X["play_time"])           # тривалість має довгий хвіст
    X = X.fillna(X.median())
    X = (X - X.min()) / (X.max() - X.min()).replace(0, 1)
    return sp.csr_matrix(X.to_numpy(np.float32))


def build_item_features(ds: Dataset, weights: dict | None = None,
                        max_text_features: int = 5000) -> sp.csr_matrix:
    """x_i = [γG·g_i, γC·c_i, γT·t_i, γM·m_i, γN·n_i, γD·d_i], кожен блок L2-нормований,
    результат нормований по рядку, щоб скалярний добуток дорівнював косинусній мірі."""
    w = {**DEFAULT_BLOCK_WEIGHTS, **(weights or {})}
    parts = []
    for name in ("genre", "category", "theme", "mechanic"):
        if name in ds.blocks and w.get(name, 0) > 0:
            B = TfidfTransformer(sublinear_tf=False).fit_transform(ds.blocks[name])   # (2.1) для ознак
            parts.append(w[name] * normalize(B))
    if w.get("numeric", 0) > 0:
        parts.append(w["numeric"] * normalize(numeric_block(ds)))
    if w.get("text", 0) > 0 and ds.items["description"].str.len().sum() > 0:
        tf = TfidfVectorizer(max_features=max_text_features, min_df=3, max_df=0.5, sublinear_tf=True)
        parts.append(w["text"] * normalize(tf.fit_transform(ds.items["description"].fillna(""))))
    X = sp.hstack(parts).tocsr().astype(np.float32)
    return normalize(X)
