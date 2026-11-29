"""Заповнення бази даних інтернет-магазину даними BoardGameGeek.

Імпортує ігри (товари, ігрова інформація, фото, жанри, категорії, теми, механіки, автор, видавець),
користувачів, їхні відгуки з оцінками, а також згенеровані на основі оцінок замовлення й перегляди.

Запуск (спочатку застосуйте міграції, запустивши бекенд магазину):
    python -m scripts.import_to_db --raw data --games 1000 --users 2000 --reset

Імпортовані користувачі мають імена bgg_000001 ... і той самий пароль, що й обліковий запис admin.
"""
from __future__ import annotations

import argparse
import time
import uuid
from datetime import datetime, timedelta, timezone
from pathlib import Path

import numpy as np
import pandas as pd
import psycopg

from recommender.config import settings

GENRES = {"Cat:Thematic": "Thematic", "Cat:Strategy": "Strategy", "Cat:War": "Wargame", "Cat:Family": "Family",
          "Cat:CGS": "Customizable", "Cat:Abstract": "Abstract", "Cat:Party": "Party", "Cat:Childrens": "Children's"}


def log(*a):
    print(time.strftime("%H:%M:%S"), *a, flush=True)


def first_flag(df: pd.DataFrame, ids: pd.Index, skip: tuple[str, ...]) -> pd.Series:
    """Для one-hot таблиці (designers/publishers) повертає першу позначену назву для кожної гри."""
    df = df.set_index("BGGId").reindex(ids).fillna(0)
    cols = [c for c in df.columns if c not in skip]
    m = df[cols].to_numpy()
    first = np.where(m.any(axis=1), m.argmax(axis=1), -1)
    return pd.Series([cols[k] if k >= 0 else None for k in first], index=ids)


def onehot_links(df: pd.DataFrame, ids: pd.Index, rename=None) -> tuple[list[str], list[tuple[int, str]]]:
    df = df.set_index("BGGId").reindex(ids).fillna(0)
    cols = [c for c in df.columns if df[c].sum() > 0]
    names = [rename(c) if rename else c for c in cols]
    pairs = [(bgg, names[j]) for bgg, row in zip(df.index, df[cols].to_numpy()) for j in np.nonzero(row)[0]]
    return names, pairs


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--raw", type=Path, default=Path("data"))
    ap.add_argument("--db-url", default=settings.database_url)
    ap.add_argument("--games", type=int, default=1000)
    ap.add_argument("--users", type=int, default=2000)
    ap.add_argument("--min-user-ratings", type=int, default=15)
    ap.add_argument("--buy-share", type=float, default=0.35, help="частка позитивно оцінених ігор, що вважаються купленими")
    ap.add_argument("--reset", action="store_true", help="очистити каталог, відгуки, замовлення й перегляди перед імпортом")
    ap.add_argument("--seed", type=int, default=42)
    a = ap.parse_args()
    rng = np.random.default_rng(a.seed)
    now = datetime.now(timezone.utc).replace(tzinfo=None)

    # ------------------------------------------------------------ дані BGG
    log("читання набору даних")
    games = pd.read_csv(a.raw / "games.csv").sort_values("NumUserRatings", ascending=False).head(a.games)
    games = games.sort_values("BGGId").reset_index(drop=True)
    ids = pd.Index(games["BGGId"])
    authors = first_flag(pd.read_csv(a.raw / "designers_reduced.csv"), ids, ("Low-Exp Designer", "(Uncredited)"))
    publishers = first_flag(pd.read_csv(a.raw / "publishers_reduced.csv"), ids, ("Low-Exp Publisher", "(Unknown)", "(Public Domain)", "(Self-Published)", "(Web published)"))
    cat_names, cat_pairs = onehot_links(pd.read_csv(a.raw / "subcategories.csv"), ids)
    theme_names, theme_pairs = onehot_links(pd.read_csv(a.raw / "themes.csv"), ids, lambda c: c.replace("Theme_", ""))
    mech_names, mech_pairs = onehot_links(pd.read_csv(a.raw / "mechanics.csv"), ids)
    genre_pairs = [(bgg, GENRES[c]) for c in GENRES for bgg in games.loc[games[c] == 1, "BGGId"]]

    ratings = pd.read_csv(a.raw / "user_ratings.csv", dtype={"BGGId": "int32", "Rating": "float32", "Username": "str"})
    ratings = ratings[ratings["BGGId"].isin(ids)].groupby(["Username", "BGGId"], as_index=False)["Rating"].max()
    counts = ratings["Username"].value_counts()
    eligible = counts[counts >= a.min_user_ratings].index.to_numpy()
    chosen = np.sort(rng.choice(eligible, min(a.users, len(eligible)), replace=False))
    ratings = ratings[ratings["Username"].isin(chosen)].reset_index(drop=True)
    log(f"ігор: {len(games)}, користувачів: {len(chosen)}, оцінок: {len(ratings)}")

    url = a.db_url.replace("postgresql+psycopg://", "postgresql://")
    with psycopg.connect(url) as con, con.cursor() as cur:
        if a.reset:
            log("очищення каталогу та взаємодій")
            cur.execute('TRUNCATE "Products", "Genres", "Category", "Themes", "Mechanics", "Reviews", "Orders", '
                        '"ProductViews", "History" RESTART IDENTITY CASCADE')
            cur.execute('DELETE FROM "AspNetUsers" WHERE "UserName" LIKE \'bgg\\_%\'')

        cur.execute('SELECT "Id" FROM "ProductTypes" WHERE "Name" = \'Game\'')
        game_type = cur.fetchone()[0]
        cur.execute('SELECT "PasswordHash" FROM "AspNetUsers" WHERE "UserName" = \'admin\'')
        row = cur.fetchone()
        password_hash = row[0] if row else None
        cur.execute('SELECT "Id" FROM "AspNetRoles" WHERE "Name" = \'User\'')
        user_role = cur.fetchone()[0]

        # ------------------------------------------------------------ довідники
        def upsert_names(table: str, names: list[str]) -> dict[str, int]:
            cur.executemany(f'INSERT INTO "{table}" ("Name") SELECT %s WHERE NOT EXISTS '
                            f'(SELECT 1 FROM "{table}" WHERE "Name" = %s)', [(n, n) for n in names])
            cur.execute(f'SELECT "Name", "Id" FROM "{table}"')
            return dict(cur.fetchall())

        genre_id = upsert_names("Genres", sorted(set(GENRES.values())))
        category_id = upsert_names("Category", cat_names)
        theme_id = upsert_names("Themes", theme_names)
        mechanic_id = upsert_names("Mechanics", mech_names)
        log(f"довідники: жанрів {len(genre_id)}, категорій {len(category_id)}, тем {len(theme_id)}, механік {len(mechanic_id)}")

        # ------------------------------------------------------------ товари
        weight = games["GameWeight"].fillna(2.5).to_numpy()
        price = np.round(15 + 11 * weight + rng.normal(0, 6, len(games)).clip(-8, 15), 0) - 0.01
        amount = rng.choice([0, 3, 5, 8, 12, 20], len(games), p=[0.07, 0.2, 0.25, 0.2, 0.18, 0.1])
        tmin = games["ComMinPlaytime"].where(games["ComMinPlaytime"] > 0, games["MfgPlaytime"]).clip(5, 600)
        tmax = games["ComMaxPlaytime"].where(games["ComMaxPlaytime"] > 0, games["MfgPlaytime"]).clip(5, 600)
        tmax = np.maximum(tmax, tmin)
        genre_of = pd.DataFrame(genre_pairs, columns=["bgg", "g"]).groupby("bgg")["g"].apply(lambda s: ", ".join(sorted(s)))
        prod_rows = []
        for k, g in games.iterrows():
            players = f"{int(g.MinPlayers)}–{int(g.MaxPlayers)}" if g.MaxPlayers > g.MinPlayers else f"{int(g.MinPlayers)}"
            desc = (f"{g.Name} ({int(g.YearPublished)}). {genre_of.get(g.BGGId, 'Board game')} game for {players} players, "
                    f"{int(tmin[k])}–{int(tmax[k])} minutes, complexity {g.GameWeight:.1f}/5.")
            prod_rows.append((g.Name[:200], desc, float(price[k]), int(amount[k]), publishers.get(g.BGGId),
                              0.0, True, game_type, int(g.BGGId)))
        cur.executemany('INSERT INTO "Products" ("Name","Description","Price","Amount","Publisher","Rating","IsActive",'
                        '"ProductTypeId","BggId") VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s)', prod_rows)
        cur.execute('SELECT "BggId", "Id" FROM "Products" WHERE "BggId" IS NOT NULL')
        pid = dict(cur.fetchall())

        gi_rows = []
        for k, g in games.iterrows():
            age = int(g.MfgAgeRec) if g.MfgAgeRec and g.MfgAgeRec > 0 else None
            gi_rows.append((pid[g.BGGId], int(max(g.MinPlayers, 1)), int(max(g.MaxPlayers, g.MinPlayers, 1)),
                            f"{int(tmin[k])}-{int(tmax[k])} min", age, authors.get(g.BGGId), None,
                            int(tmin[k]), int(tmax[k]), float(g.GameWeight) if g.GameWeight > 0 else None,
                            int(g.YearPublished) if g.YearPublished > 0 else None))
        cur.executemany('INSERT INTO "GameInfos" ("ProductId","MinAmountOfPlayers","MaxAmountOfPlayers","TimeOfGame",'
                        '"AgeLimit","Author","Composition","MinPlayTime","MaxPlayTime","Weight","YearPublished") '
                        'VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)', gi_rows)
        cur.execute('SELECT p."BggId", gi."Id" FROM "GameInfos" gi JOIN "Products" p ON p."Id" = gi."ProductId" '
                    'WHERE p."BggId" IS NOT NULL')
        gid = dict(cur.fetchall())

        cur.executemany('INSERT INTO "ProductPhotos" ("Url","ProductId","IsMain") VALUES (%s,%s,true)',
                        [(g.ImagePath, pid[g.BGGId]) for g in games.itertuples() if isinstance(g.ImagePath, str)])
        cur.executemany('INSERT INTO "GenreGames" ("GenreId","GameInfoId") VALUES (%s,%s)',
                        [(genre_id[n], gid[b]) for b, n in genre_pairs])
        cur.executemany('INSERT INTO "CategoryGames" ("CategoryId","GameInfoId") VALUES (%s,%s)',
                        [(category_id[n], gid[b]) for b, n in cat_pairs])
        cur.executemany('INSERT INTO "MechanicGames" ("MechanicId","GameInfoId") VALUES (%s,%s)',
                        [(mechanic_id[n], gid[b]) for b, n in mech_pairs])
        cur.executemany('INSERT INTO "ThemeProducts" ("ThemeId","ProductId") VALUES (%s,%s)',
                        [(theme_id[n], pid[b]) for b, n in theme_pairs])
        log(f"товари: {len(pid)}, зв'язки: жанри {len(genre_pairs)}, категорії {len(cat_pairs)}, "
            f"механіки {len(mech_pairs)}, теми {len(theme_pairs)}")

        # ------------------------------------------------------------ користувачі
        names = {u: f"bgg_{n + 1:06d}" for n, u in enumerate(chosen)}
        user_rows = [(names[u], names[u].upper(), f"{names[u]}@example.com", f"{names[u]}@example.com".upper(),
                      True, password_hash, str(uuid.uuid4()).upper().replace("-", ""), str(uuid.uuid4()),
                      False, False, True, 0, f"Imported user {n + 1}", "", "")
                     for n, u in enumerate(chosen)]
        cur.executemany('INSERT INTO "AspNetUsers" ("UserName","NormalizedUserName","Email","NormalizedEmail",'
                        '"EmailConfirmed","PasswordHash","SecurityStamp","ConcurrencyStamp","PhoneNumberConfirmed",'
                        '"TwoFactorEnabled","LockoutEnabled","AccessFailedCount","Fullname","Description","Interests") '
                        'VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)', user_rows)
        cur.execute('SELECT "UserName", "Id" FROM "AspNetUsers" WHERE "UserName" LIKE \'bgg\\_%\'')
        uid_by_name = dict(cur.fetchall())
        uid = {u: uid_by_name[names[u]] for u in chosen}
        cur.executemany('INSERT INTO "AspNetUserRoles" ("UserId","RoleId") VALUES (%s,%s)',
                        [(i, user_role) for i in uid.values()])
        log(f"користувачі: {len(uid)}")

        # ------------------------------------------------------------ відгуки, замовлення, перегляди
        ratings["user_id"] = ratings["Username"].map(uid)
        ratings["product_id"] = ratings["BGGId"].map(pid)
        ratings["stars"] = (ratings["Rating"] / 2).round().clip(1, 5).astype(int)
        span = 730 * 24 * 3600
        ratings["date"] = [now - timedelta(seconds=int(s)) for s in rng.integers(3600, span, len(ratings))]
        with cur.copy('COPY "Reviews" ("UserId","ProductId","Text","Rating","Date","NumOfPositiveReactions",'
                      '"NumOfNegativeReactions") FROM STDIN') as cp:
            for r in ratings.itertuples():
                cp.write_row((r.user_id, r.product_id, None, r.stars, r.date, 0, 0))
        cur.execute('UPDATE "Products" p SET "Rating" = s.avg FROM (SELECT "ProductId", AVG("Rating")::real avg '
                    'FROM "Reviews" GROUP BY "ProductId") s WHERE s."ProductId" = p."Id"')

        price_of = dict(zip(games["BGGId"].map(pid), price))
        bought = ratings[(ratings["Rating"] >= 7) & (rng.random(len(ratings)) < a.buy_share)]
        n_orders = n_items = 0
        for user, grp in bought.groupby("user_id"):
            grp = grp.sort_values("date")
            for start in range(0, len(grp), 3):
                chunk = grp.iloc[start:start + 3]
                created = chunk["date"].min() - timedelta(days=int(rng.integers(5, 30)))
                total = float(sum(price_of[p] for p in chunk["product_id"]))
                cur.execute('INSERT INTO "Orders" ("UserId","Status","CreationDate","EstimatedDeliveryDate",'
                            '"PaymentType","DeliveryType","Price") VALUES (%s,7,%s,%s,1,1,%s) RETURNING "Id"',
                            (int(user), created, created + timedelta(days=5), round(total, 2)))
                oid = cur.fetchone()[0]
                cur.executemany('INSERT INTO "ProductOrders" ("OrderId","ProductId","Count","Price") VALUES (%s,%s,1,%s)',
                                [(oid, int(p), float(price_of[p])) for p in chunk["product_id"]])
                n_orders += 1; n_items += len(chunk)

        # перегляди: перед кожним оцінюванням гру переглядали 1-3 рази; плюс кілька переглядів популярних ігор
        pop = ratings["product_id"].value_counts().index.to_numpy()[:200]
        n_views = 0
        with cur.copy('COPY "ProductViews" ("UserId","ProductId","ViewedAt") FROM STDIN') as cp:
            for r in ratings.itertuples():
                for _ in range(int(rng.integers(1, 4))):
                    cp.write_row((r.user_id, r.product_id, r.date - timedelta(days=int(rng.integers(1, 40)))))
                    n_views += 1
            for user in uid.values():
                for p in rng.choice(pop, 3, replace=False):
                    cp.write_row((user, int(p), now - timedelta(days=int(rng.integers(1, 365)))))
                    n_views += 1
        con.commit()
        log(f"відгуки: {len(ratings)}, замовлення: {n_orders} ({n_items} позицій), перегляди: {n_views}")
    log("готово")


if __name__ == "__main__":
    main()
