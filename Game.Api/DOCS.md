# Game Store API — Documentation

## What this project is

A minimal ASP.NET Core Web API that manages a game catalogue stored in a **SQLite** database. It uses **Entity Framework Core** for database access and runs migrations automatically on startup.

---

## Project structure

```
Game.Api/
├── Program.cs                  # App entry point — wires everything together
├── Data/
│   ├── GameStoreContext.cs     # EF Core DbContext — represents the database
│   └── DataExtensions.cs      # Helpers: register DB service + run migrations
├── Models/
│   ├── Game.cs                 # "Gamee" entity — maps to the Games table
│   └── Genre.cs                # Genre entity — maps to the Genres table
├── Dtos/
│   ├── GameDto.cs              # What GET /games returns per game (includes genre name)
│   ├── GameDetailsDto.cs       # What GET /games/{id} and POST returns (uses GenreId)
│   ├── CreateGameDto.cs        # Body expected by POST /games
│   └── UpdateGameDto.cs        # Body expected by PUT /games/{id}
└── Endpoints/
    └── GamesEndpoints.cs       # All five API routes defined here
```

---

## File-by-file explanation

### `Program.cs`
The entry point. Three things happen here:
1. `builder.AddGameStoreDb()` — registers the SQLite DB and seeds genres if the table is empty.
2. `app.MigrateDb()` — runs any pending EF Core migrations so the schema is always up to date on startup.
3. `app.MapGamesEndpoints()` — registers all the `/games` routes.

---

### `Data/GameStoreContext.cs`
The EF Core **DbContext**. It declares two tables:
- `Games` → maps to the `Gamee` model class
- `Genres` → maps to the `Genre` model class

EF Core uses this class to generate SQL queries and track changes.

---

### `Data/DataExtensions.cs`
Two extension methods that keep `Program.cs` clean:

- **`AddGameStoreDb`** — reads the connection string from `appsettings.json` (`GameStoreDb`), registers SQLite, and seeds 5 default genres (Action, Adventure, RPG, Sports, Strategy) the first time the database is created.
- **`MigrateDb`** — calls `context.Database.Migrate()` so schema changes (migrations) are applied automatically every time the app starts.

---

### `Models/Game.cs`
The database entity for a game. Key points:
- Class is named `Gamee` (double-e) — typo in the original code, but harmless since EF Core maps it to a table called `Games` via the DbContext.
- `GenreId` is a **foreign key** that links each game to a row in the `Genres` table.
- `Genre?` is the **navigation property** EF Core uses when you call `.Include(g => g.Genre)`.
- `RelaseDate` is a typo for `ReleaseDate` — consistent throughout so it doesn't break anything.

---

### `Models/Genre.cs`
Simple entity with `Id` and `Name`. Seeded with 5 default values on first run (see `DataExtensions.cs`).

---

### `Dtos/` — Data Transfer Objects

DTOs are what the API sends/receives over HTTP. They are intentionally different from the model so you control exactly what data is exposed.

| DTO | Used by | What it contains |
|---|---|---|
| `GameDto` | `GET /games` response | Id, Name, **Genre name (string)**, Price, ReleaseDate |
| `GameDetailsDto` | `GET /games/{id}` and `POST` response | Id, Name, **GenreId (int)**, Price, ReleaseDate |
| `CreateGameDto` | `POST /games` request body | Name, GenreId, Price, ReleaseDate — with validation |
| `UpdateGameDto` | `PUT /games/{id}` request body | Name, GenreId, Price, ReleaseDate |

`GameDto` includes the genre **name** (e.g. `"Action"`) because the list view joins to the Genres table. `GameDetailsDto` uses `GenreId` (the raw integer) because the single-game and write operations don't need the join.

---

### `Endpoints/GamesEndpoints.cs`
All routes are grouped under `/games` via `app.MapGroup("/games")`.

#### `GET /games`
Returns all games as a list of `GameDto`.

Uses `.Include(g => g.Genre)` to join the Genres table so the genre **name** can be included in the response. `.ToListAsync()` executes the query and returns the results.

```
Response: 200 OK
[{ "id": 1, "name": "...", "genre": "Action", "price": 19.99, "releaseDate": "..." }]
```

#### `GET /games/{id}`
Returns a single game by its ID as `GameDetailsDto`.

Uses `FindAsync(id)` which hits the primary key index directly (fast). Returns `404 Not Found` if no game exists with that ID.

```
Response: 200 OK  |  404 Not Found
```

#### `POST /games`
Creates a new game in the database.

Reads a `CreateGameDto` from the request body, creates a `Gamee` entity, adds it to the DbContext, and calls `SaveChangesAsync()` to persist it. Returns `201 Created` with a `Location` header pointing to `GET /games/{newId}`.

```
Request body: { "name": "...", "genreId": 1, "price": 29.99, "releaseDate": "2024-01-01" }
Response: 201 Created
```

#### `PUT /games/{id}`
Updates an existing game in the database.

Looks up the game with `FindAsync`. If not found, returns `404`. Otherwise updates the fields on the tracked entity and calls `SaveChangesAsync()` — EF Core detects what changed and issues the minimal `UPDATE` SQL.

```
Request body: { "name": "...", "genreId": 2, "price": 39.99, "releaseDate": "2024-06-01" }
Response: 204 No Content  |  404 Not Found
```

#### `DELETE /games/{id}`
Deletes a game from the database by ID.

Uses `ExecuteDeleteAsync()` which runs a single `DELETE` SQL statement directly without first loading the entity into memory — more efficient than `FindAsync` + `Remove` + `SaveChangesAsync`.

```
Response: 204 No Content
```

---

## How data flows (example: POST /games)

```
HTTP Request (JSON body)
        ↓
CreateGameDto  ← ASP.NET deserializes and validates the body
        ↓
Gamee entity   ← manually mapped from DTO in the endpoint
        ↓
dbContext.Games.Add(game)   ← EF Core starts tracking the new entity
        ↓
SaveChangesAsync()          ← EF Core generates INSERT SQL → SQLite
        ↓
GameDetailsDto              ← mapped from the saved entity (now has a real Id)
        ↓
HTTP 201 Created (JSON body + Location header)
```

---

## Known quirks in the code

| Quirk | Location | Impact |
|---|---|---|
| `Gamee` class name (double-e) | `Models/Game.cs` | None — EF Core table is named `Games` |
| `RelaseDate` (missing 'e') | `Models/Game.cs`, endpoints | None — consistent everywhere |
| `private static readonly List<GameDto> games` | `GamesEndpoints.cs:13` | Unused — leftover from before DB migration, safe to delete |
