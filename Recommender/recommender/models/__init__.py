from .als import ALSRecommender
from .base import Recommender, minmax, zscore
from .content import ContentRecommender
from .hybrid import CascadeHybrid, HybridRecommender, SwitchingHybrid, WeightedHybrid
from .itemknn import ItemKNNRecommender
from .popularity import PopularityRecommender

__all__ = ["Recommender", "minmax", "zscore", "PopularityRecommender", "ContentRecommender", "ItemKNNRecommender",
           "ALSRecommender", "HybridRecommender", "WeightedHybrid", "SwitchingHybrid", "CascadeHybrid"]
