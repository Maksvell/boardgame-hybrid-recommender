# Гібридна рекомендаційна система для платформи електронної комерції настільних ігор

Програмна частина магістерської дисертації «Гібридна рекомендаційна система для платформ електронної комерції настільних ігор» (КПІ ім. Ігоря Сікорського, факультет інформатики та обчислювальної техніки, кафедра інформаційних систем та технологій, 2026).

Автор: Максим Іваніцький, група ІС-51мп. Науковий керівник: к.т.н., доц. Юрій Тимошин.

## Склад репозиторію

| Папка | Вміст |
|---|---|
| `BoardGamesProject` | серверна частина платформи: ASP.NET Core 8 Web API, бізнес-логіка, доступ до даних (Entity Framework Core, PostgreSQL), модульні тести (xUnit, Moq) |
| `Client` | клієнтський застосунок: React 18, TypeScript, Redux Toolkit, MUI, Vite |
| `Recommender` | рекомендаційний модуль на Python (FastAPI): контентна модель, item-kNN, ALS, гібридні схеми, переранжування MMR, скрипти експериментів і їхні результати |

Серверна частина звертається до рекомендаційного модуля через REST API. Якщо модуль не відповідає за 300 мс, покупець бачить популярні ігри.

## Запуск

Потрібні .NET 8 SDK, Node.js 20 або новіший, Python 3.11 або новіший і PostgreSQL.

**1. Серверна частина.** Скопіюйте `BoardGamesProject/BoardGamesProject.WebAPI/appsettings.Development.example.json` у `appsettings.Development.json` поруч і заповніть пароль до PostgreSQL, ключ підпису JWT, тестові ключі Stripe і налаштування SMTP. Пароль до бази вкажіть також у `appsettings.json`. Потім:

```
cd BoardGamesProject/BoardGamesProject.WebAPI
dotnet run --launch-profile https
```

API працює на https://localhost:7038. Під час першого запуску міграції створюють базу `BoardGameDB`, а початкові дані додають ролі й обліковий запис адміністратора.

**2. Рекомендаційний модуль.** Встановлення, заповнення бази даними BoardGameGeek і запуск описано в [`Recommender/README.md`](Recommender/README.md). Коротко:

```
cd Recommender
py -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
copy .env.example .env
uvicorn recommender.api:app --port 8001
```

Сирі дані BoardGameGeek у репозиторій не входять. Їх можна завантажити з Kaggle: [Board Games Database from BoardGameGeek](https://www.kaggle.com/datasets/threnjen/board-games-database-from-boardgamegeek).

**3. Клієнт.**

```
cd Client
npm install
npm run dev
```

Застосунок відкривається на http://localhost:5173. Запити до `/api` Vite передає серверній частині.

## Тести

```
cd BoardGamesProject
powershell -ExecutionPolicy Bypass -File .\run-tests.ps1   # модульні тести й покриття серверної частини

cd Recommender
python -m pytest -q                                        # тести рекомендаційного модуля
```

## Експерименти

Скрипти в `Recommender/scripts` готують підмножину BoardGameGeek, підбирають параметри моделей, порівнюють їх і вимірюють час відповіді сервісу. Отримані результати лежать у `Recommender/results`.
