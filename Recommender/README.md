# Рекомендаційний модуль платформи електронної комерції настільних ігор

Окремий сервіс на Python/FastAPI, який формує персональні рекомендації та списки схожих ігор.
Серверна частина магазину (ASP.NET Core) звертається до нього через HTTP.

Номери формул у дужках відповідають тексту магістерської дисертації.

## Структура

```
recommender/
  config.py        налаштування (змінні середовища REC_*)
  data.py          структура Dataset, завантаження BoardGameGeek і PostgreSQL, формула переваги (2.2)
  features.py      вектор ознак гри (2.6): жанри, категорії, теми, механіки, числові ознаки, опис
  models/          popularity, content, itemknn, als, hybrid (weighted / switching / cascade)
  rerank.py        обмеження (2.28), корисність (2.30), MMR (2.32)
  metrics.py       precision@k, recall@k, NDCG@k, ILD, novelty
  evaluation.py    поділ даних, холодний старт, обчислення метрик
  registry.py      реєстр моделей
  service.py       побудова/завантаження моделей, перерахунок у фоні
  api.py           REST API
scripts/
  prepare_bgg.py      підготовка підмножини BoardGameGeek
  run_experiments.py  підбір параметрів і порівняння моделей
  make_plots.py       графіки результатів
tests/                модульні тести
```

## Встановлення (Windows, PowerShell)

```
cd Recommender
py -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
```

CSV-файли набору даних Kaggle мають лежати в `Recommender\data\`.

## Підготовка даних і експеримент

```
python -m scripts.prepare_bgg --raw data --out data/bgg_subset
python -m scripts.run_experiments --data data/bgg_subset --out results
python -m scripts.make_plots --results results
copy results\best_params.json artifacts\
```

Підготовка займає близько хвилини, експеримент 30–40 хвилин. Результати записуються в `results/`.

## Заповнення бази даних магазину

1. Запустіть бекенд магазину один раз, щоб застосувати міграції (зокрема `AddMechanicsViewsAndBggData`)
   і створити обліковий запис `admin`.
2. Імпортуйте ігри та користувачів з BoardGameGeek:

```
python -m scripts.import_to_db --raw data --games 1000 --users 2000 --reset ^
       --db-url postgresql://postgres:ПАРОЛЬ@localhost:5432/BoardGameDB
```

Скрипт очищає каталог, відгуки, замовлення й перегляди (`--reset`), після чого додає 1000 ігор
з жанрами, категоріями, темами, механіками, автором, видавцем і фото, 2000 користувачів `bgg_000001`...
з паролем облікового запису `admin`, їхні відгуки, а також згенеровані на основі оцінок замовлення
та перегляди. Ціни й залишки на складі генеруються випадково, бо в BoardGameGeek їх немає.

## Запуск сервісу

Спочатку створіть файл `.env` (скопіюйте `.env.example`) і вкажіть у `REC_DATABASE_URL` пароль до PostgreSQL
з `appsettings.json` бекенду. Без цього сервіс не зможе прочитати базу магазину й не запуститься.

```
uvicorn recommender.api:app --port 8001
```

Під час запуску моделі будуються з актуальних даних магазину (кілька секунд). У журналі з'являється рядок
`моделі побудовано: джерело db, користувачів ..., ігор ..., взаємодій ...` — числа мають відповідати базі.
Те саме показує `GET /models`. Документація API: http://localhost:8001/docs

| Запит | Призначення |
|---|---|
| `GET /recommendations/{user_id}?k=10&model=weighted_hybrid&players=4&age=12` | персональні рекомендації |
| `POST /recommendations` | рекомендації за переданою історією (новий користувач) |
| `GET /similar/{item_id}?k=10&model=content` | схожі ігри |
| `GET /popular?k=10` | популярні ігри |
| `GET /models` | доступні моделі та їх параметри |
| `POST /refit` | перерахунок моделей (заголовок `X-Admin-Token`, якщо задано `REC_ADMIN_TOKEN`) |
| `GET /health` | перевірка працездатності |

Моделі: `popularity`, `content`, `itemknn`, `als`, `weighted_hybrid`, `switching_hybrid`, `cascade_hybrid`.

За замовчуванням сервіс працює з базою магазину (`REC_SOURCE=db`): ідентифікатори ігор у відповідях
збігаються з `Products.Id`, а взаємодії формуються з таблиць `Reviews`, `Orders`/`ProductOrders`
і `ProductViews` за формулою (2.2). Режим `REC_SOURCE=bgg` потрібен лише для роботи з підготовленим набором
BoardGameGeek поза магазином: його ідентифікатори з базою магазину не збігаються. Моделі для цього режиму
кешуються в `artifacts/registry_bgg.pkl`.

Серверна частина магазину звертається до модуля за адресою з розділу `Recommender` у `appsettings.json`
(`BaseUrl`, `TimeoutMs`, `DefaultModel`). Якщо модуль недоступний, магазин показує популярні ігри, однакові
для всіх користувачів, а в журнал бекенду записується помилка `Recommender request ... failed`.

## Тести

```
python -m pytest -q
```
