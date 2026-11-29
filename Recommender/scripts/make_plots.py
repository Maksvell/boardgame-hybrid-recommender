"""Графіки для звіту з результатів scripts/run_experiments.py."""
import argparse
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import pandas as pd

SLOTS = ["#2a78d6", "#eb6834", "#1baf7a", "#eda100", "#e87ba4", "#008300", "#6250d6", "#e34948"]
MARKERS = ["o", "s", "^", "D", "v", "P", "X", "*"]
NAMES = {"popularity": "Популярність", "content": "Контентна", "itemknn": "Item-kNN", "als": "ALS",
         "weighted_hybrid": "Зважений гібрид", "switching_hybrid": "Перемикальний гібрид",
         "cascade_hybrid": "Каскадний гібрид", "weighted_hybrid+rerank": "Зважений гібрид + MMR"}
plt.rcParams.update({"font.family": "Liberation Serif", "font.size": 12, "axes.spines.top": False,
                     "axes.spines.right": False, "axes.grid": True, "grid.color": "#dddddd", "grid.linewidth": 0.6,
                     "axes.axisbelow": True})


def models_bar(res: Path, out: Path):
    df = pd.read_csv(res / "test_results.csv")
    order = ["popularity", "content", "itemknn", "als", "switching_hybrid", "cascade_hybrid",
             "weighted_hybrid", "weighted_hybrid+rerank"]
    fig, ax = plt.subplots(figsize=(8, 4.2))
    w = 0.38
    for j, (scen, lab) in enumerate((("warm", "повна історія"), ("cold3", "холодний старт (3 оцінки)"))):
        d = df[df.scenario == scen].set_index("model").reindex(order)
        x = [i + (j - 0.5) * (w + 0.02) for i in range(len(order))]
        bars = ax.bar(x, d["ndcg"], w, color=SLOTS[j], label=lab, edgecolor="white", linewidth=1)
        for xi, v in zip(x, d["ndcg"]):
            ax.text(xi, v + 0.003, f"{v:.3f}", ha="center", va="bottom", fontsize=8.5, rotation=90)
    ax.set_xticks(range(len(order)))
    ax.set_xticklabels([NAMES[m] for m in order], rotation=30, ha="right")
    ax.set_ylabel("NDCG@10")
    ax.set_ylim(0, df["ndcg"].max() * 1.25)
    ax.legend(frameon=False, loc="upper left")
    fig.tight_layout(); fig.savefig(out / "fig_models_ndcg.png", dpi=250); plt.close(fig)


def cold_curve(res: Path, out: Path):
    df = pd.read_csv(res / "cold_curve.csv")
    fig, ax = plt.subplots(figsize=(7.5, 4.2))
    for k, m in enumerate(["popularity", "content", "itemknn", "als", "switching_hybrid", "weighted_hybrid"]):
        d = df[df.model == m]
        ax.plot(d["history"], d["ndcg"], marker=MARKERS[k], color=SLOTS[k], lw=2, ms=7, label=NAMES[m])
    ax.set_xscale("log"); ax.set_xticks([1, 2, 3, 5, 10, 20]); ax.set_xticklabels(["1", "2", "3", "5", "10", "20"])
    ax.set_xlabel("кількість оцінок користувача в історії"); ax.set_ylabel("NDCG@10")
    ax.legend(frameon=False, fontsize=10, ncol=2)
    fig.tight_layout(); fig.savefig(out / "fig_cold_curve.png", dpi=250); plt.close(fig)


def rerank_tradeoff(res: Path, out: Path):
    df = pd.read_csv(res / "rerank_val.csv")
    fig, ax = plt.subplots(figsize=(7, 4.2))
    for k, l3 in enumerate(sorted(df["lambda_novelty"].unique())):
        d = df[df.lambda_novelty == l3].sort_values("beta", ascending=False)
        ax.plot(d["ild"], d["ndcg"], marker=MARKERS[k], color=SLOTS[k], lw=2, ms=7, label=f"λ₃ = {l3:g}")
        for _, r in d.iterrows():
            if l3 == 0:
                ax.annotate(f"β={r['beta']:g}", (r["ild"], r["ndcg"]), textcoords="offset points", xytext=(5, 5), fontsize=9)
    ax.set_xlabel("різноманітність ILD@10"); ax.set_ylabel("NDCG@10")
    ax.set_ylim(0.150, 0.165)
    ax.legend(frameon=False)
    fig.tight_layout(); fig.savefig(out / "fig_rerank.png", dpi=250); plt.close(fig)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--results", type=Path, default=Path("results"))
    a = ap.parse_args()
    models_bar(a.results, a.results); cold_curve(a.results, a.results); rerank_tradeoff(a.results, a.results)
    print("графіки збережено в", a.results)


if __name__ == "__main__":
    main()
