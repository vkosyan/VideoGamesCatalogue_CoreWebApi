# Video Games Catalogue — ASP.NET Core Web API

A RESTful back-end for browsing and managing a video game catalogue, built with **ASP.NET Core (.NET 8)** and **Entity Framework Core** using the **Code First** approach.

A companion Angular front-end (`video-games-catalogue-angular/`) provides a two-page UI: a browse page and an add/edit page.

---

## Table of Contents

- [Solution Structure](#solution-structure)
- [Technology Stack](#technology-stack)
- [Database Design (Code First)](#database-design-code-first)
- [Setup & Running](#setup--running)
- [API Endpoints](#api-endpoints)
- [Unit Tests](#unit-tests)
- [CORS Configuration](#cors-configuration)

---

## Solution Structure

```
VideoGamesCatalogue_CoreWebApi/        ← ASP.NET Core Web API
│   Controllers/
│       GameController.cs              ← All game, platform, genre endpoints
│   Data/
│       AppDbContext.cs                ← EF Core DbContext
│   Models/
│       Game.cs                        ← Games entity
│       Platform.cs                    ← Platforms entity
│       Genre.cs                       ← Genres entity
│   Migrations/                        ← EF Core Code First migrations
│   appsettings.json                   ← Connection string configuration
│   Program.cs                         ← App startup and DI setup

VideoGamesCatalogue.Tests/             ← xUnit test project
│   Controllers/
│       GamesControllerTests.cs        ← Controller unit tests
│   UnitTest1.cs                       ← Model unit tests

video-games-catalogue-angular/         ← Angular front-end (separate project)
```

---

## Technology Stack

| Layer | Technology |
|---|---|
| API Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 9 (SQL Server) |
| Database | SQL Server / LocalDB |
| Testing | xUnit, EF Core InMemory |
| Front-end | Angular 18 |

---

## Database Design (Code First)

> The database schema is defined entirely in C# model classes and generated via EF Core migrations — **Code First only**.

### Tables

#### `Platforms`
| Column | Type | Notes |
|---|---|---|
| `PlatformId` | int | Primary key, auto-increment |
| `PlatformName` | nvarchar | Required |

#### `Genres`
| Column | Type | Notes |
|---|---|---|
| `GenreId` | int | Primary key, auto-increment |
| `GenreName` | nvarchar | Required |

#### `Games`
| Column | Type | Notes |
|---|---|---|
| `GameId` | int | Primary key, auto-increment |
| `Title` | nvarchar | Required |
| `Developer` | nvarchar | Required |
| `Publisher` | nvarchar | Required |
| `ReleaseDate` | datetime2 | Required |
| `Description` | nvarchar | Optional |
| `PlatformId` | int | Foreign key → Platforms |
| `GenreId` | int | Foreign key → Genres |

### Relationships

- A **Game** belongs to one **Platform** (many-to-one, cascade delete)
- A **Game** belongs to one **Genre** (many-to-one, cascade delete)

---

## Setup & Running

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server Express (LocalDB is included with Visual Studio)
- [Node.js / npm](https://nodejs.org/) (for the Angular front-end only)

### 1. Configure the database connection

Edit `VideoGamesCatalogue_CoreWebApi/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GameCatalogueDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Replace the connection string with your SQL Server instance if needed.

### 2. Apply migrations (create the database)

From the solution root in a terminal:

```powershell
cd VideoGamesCatalogue_CoreWebApi
dotnet ef database update
```

This will create the `GameCatalogueDb` database with all tables automatically from the Code First migrations.

### 3. Run the API

```powershell
dotnet run --project VideoGamesCatalogue_CoreWebApi
```

The API will start at `https://localhost:7282` by default.

### 4. Run the Angular front-end (optional)

```powershell
cd video-games-catalogue-angular
npm install
ng serve
```

Navigate to `http://localhost:4200`.

---

## API Endpoints

All endpoints are under the base path: `/api/game`

### Games

| Method | Route | Description | Request Body | Response |
|---|---|---|---|---|
| `GET` | `/api/game/GetGames` | Get all games (with platform and genre) | — | `200 OK` — array of games |
| `GET` | `/api/game/{id}` | Get a single game by ID | — | `200 OK` — game object / `404 Not Found` |
| `POST` | `/api/game` | Create a new game | Game JSON | `201 Created` — created game |
| `PUT` | `/api/game/{id}` | Update an existing game | Game JSON | `204 No Content` / `400 Bad Request` / `404 Not Found` |
| `DELETE` | `/api/game/{id}` | Delete a game by ID | — | `204 No Content` / `404 Not Found` |

### Platforms

| Method | Route | Description | Response |
|---|---|---|---|
| `GET` | `/api/game/GetPlatforms` | Get all platforms | `200 OK` — array of platforms |

### Genres

| Method | Route | Description | Response |
|---|---|---|---|
| `GET` | `/api/game/GetGenres` | Get all genres | `200 OK` — array of genres |

### Example: Create a Game

```http
POST /api/game
Content-Type: application/json

{
  "title": "The Legend of Zelda",
  "developer": "Nintendo",
  "publisher": "Nintendo",
  "releaseDate": "1986-02-21",
  "description": "A classic action-adventure game.",
  "platformId": 1,
  "genreId": 2
}
```

### Example: Update a Game

```http
PUT /api/game/1
Content-Type: application/json

{
  "gameId": 1,
  "title": "The Legend of Zelda (Updated)",
  "developer": "Nintendo",
  "publisher": "Nintendo",
  "releaseDate": "1986-02-21",
  "description": "Updated description.",
  "platformId": 1,
  "genreId": 2
}
```

---

## Unit Tests

The `VideoGamesCatalogue.Tests` project uses **xUnit** and **EF Core InMemory** — no database connection required to run tests.

### Running tests

```powershell
dotnet test
```

### What is tested

| Test | What it verifies |
|---|---|
| `GetGames_ReturnsAllGames` | Returns full list of games including related platform and genre |
| `GetGame_ReturnsNotFound_WhenGameDoesNotExist` | `GET /{id}` returns `404` for a missing ID |
| `GetPlatforms_ReturnsAllPlatforms` | Returns full list of platforms |
| `GetGenres_ReturnsAllGenres` | Returns full list of genres |
| `CreateGame_AddsGameToDatabase` | Game is persisted after `POST` |
| `CreateGame_ReturnsCreatedAtAction` | `POST` returns `201 CreatedAtAction` with the created game |
| `UpdateGame_UpdatesExistingGame` | `PUT` modifies the existing record and returns `204` |
| `UpdateGame_ReturnsBadRequest_WhenIdsMismatch` | `PUT` returns `400` when route ID and body ID differ |
| `UpdateGame_ReturnsNotFound_WhenGameDoesNotExist` | `PUT` returns `404` for a missing game |
| `DeleteGame_RemovesGameFromDatabase` | Game is removed after `DELETE` |
| `DeleteGame_ReturnsNotFound_WhenGameDoesNotExist` | `DELETE` returns `404` for a missing game |
| `Game_CanBeCreated` | The `Games` model can be instantiated with correct property values |

---

## CORS Configuration

The API allows cross-origin requests from the Angular development server:

- `http://localhost:4200`
- `https://localhost:4200`

This is configured in `Program.cs` via the `allowCors` policy. To allow a different origin, update the `WithOrigins(...)` call in `Program.cs`.
