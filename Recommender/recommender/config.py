"""Налаштування модуля. Значення можна перевизначити змінними середовища з префіксом REC_."""
from pathlib import Path

from pydantic_settings import BaseSettings, SettingsConfigDict

ROOT = Path(__file__).resolve().parent.parent


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="REC_", env_file=ROOT / ".env", extra="ignore")

    # джерело даних для сервісу: "db" (PostgreSQL магазину) або "bgg" (підготовлений набір BoardGameGeek).
    # Магазин працює лише з "db": у режимі "bgg" ідентифікатори користувачів та ігор не збігаються з базою магазину.
    source: str = "db"
    database_url: str = "postgresql+psycopg://postgres:postgres@localhost:5432/BoardGameDB"
    data_dir: Path = ROOT / "data"
    artifacts_dir: Path = ROOT / "artifacts"

    default_model: str = "weighted_hybrid"
    default_k: int = 10
    positive_threshold: float = 7.0   # оцінка BGG (1-10), з якої взаємодія вважається позитивною
    random_seed: int = 42
    admin_token: str = ""            # якщо задано, /refit вимагає заголовок X-Admin-Token


settings = Settings()
