# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

A REST API for seating guest groups at restaurant tables: ASP.NET Core 8, EF Core with SQL Server, MediatR and Polly. It is one project in the C# monorepo (also see `../CLAUDE.md`). There is no lint config.

## Commands

Run from this folder.

```powershell
dotnet build TestTaskCrossager/TestTaskCrossager.csproj
dotnet test TestTaskCrossager.Tests/TestTaskCrossager.Tests.csproj
dotnet test TestTaskCrossager.Tests/TestTaskCrossager.Tests.csproj --filter "FullyQualifiedName~Leave_RemovesOnlyWaitingGroups"
docker compose up -d --build   # SQL Server + API, Swagger at http://localhost:8080/swagger
docker compose down            # add -v to also delete the database volume
```

Compose needs `.env` (git-ignored, copy `.env.example`). SQL Server applies `MSSQL_SA_PASSWORD` only when the volume is first created, so after changing it run `docker compose down -v` (deletes all data).

The integration tests (`GroupsApiTests`) run the real API against LocalDB, one temporary database per test. Set `TEST_SQL_CONNECTION` (a connection string without `Database`) to use another server. `ParallelCreates_HeavyBurst_AllSucceed` is skipped on purpose until seating is serialized.

To run the API outside Docker, start only the database and supply the connection string, which is empty in both `appsettings*.json` files:

```powershell
docker compose up -d sqlserver
$env:ConnectionStrings__RestaurantDatabase = "Server=localhost,1437;Database=Restaurant;User Id=sa;Password=<MSSQL_SA_PASSWORD from .env>;Encrypt=False;TrustServerCertificate=True"
dotnet run --project TestTaskCrossager --launch-profile http   # http://localhost:5044/swagger
```

Compose publishes SQL Server on host port **1437**.

## Database

At startup `Data/DatabaseInitializer` applies the EF migrations in `Data/Migrations` (`MigrateAsync`) and seeds ten tables (capacity 2 to 6) if there are none. After changing the model in `RestaurantDbContext`, add a migration:

```powershell
dotnet tool restore
$env:ConnectionStrings__RestaurantDatabase = "Server=(localdb)\MSSQLLocalDB;Database=Restaurant;Integrated Security=true"
dotnet ef migrations add <Name> --project TestTaskCrossager --output-dir Data/Migrations
```

A database created before migrations (by `EnsureCreated`) has the tables but no migration history, so `MigrateAsync` fails on it. Recreate it (`docker compose down -v`, which deletes all data).

## Architecture

A request goes `Controllers/GroupsController` → MediatR command and handler (`Application/GuestGroups/Commands`) → repositories and `IUnitOfWork` (interfaces in `Application/Interfaces`, implementations in `Infrastructure/Persistence`). Seat selection is pure logic in `Services/SeatingService`, without database access.

Handlers do not throw for expected failures. They return `Result` / `Result<T>` with an `ErrorCode`, and `Errors/ErrorExtensions.ToActionResult` maps it to `ProblemDetails` (404, 409, 500, otherwise 400). A new error code needs a `[Description]` and, unless 400 is right, a case in that switch. Server errors must not expose exception text to the client.

### Seating rules

A group is `Waiting`, `Seated`, `Completed` or `Left`. A table can be shared by several groups while seats remain.

- **Create** (`POST api/v1/groups`, size 1 to 6): the group is queued if any waiting group of the same or smaller size exists. Otherwise it gets the smallest empty table that fits, else the occupied table with the fewest free seats that still fits.
- **Complete** (`POST api/v1/groups/complete`): only a seated group. The freed seats are filled from the queue in arrival order, skipping groups that do not fit.
- **Leave** (`POST api/v1/groups/leave`): only a waiting group, done as one conditional `ExecuteUpdate` with no transaction.

### Concurrency

Create and Complete run in a `Serializable` transaction, inside a Polly pipeline (`Helpers/ServiceExtensions`) that retries SQL deadlocks (error 1205) and clears the change tracker before each retry. EF Core can wrap that error (`InvalidOperationException` → `DbUpdateException` → `SqlException` from `SaveChangesAsync`), so test for it with `IsDeadlock()`, which walks the inner exceptions. There are only 3 retries: many simultaneous creates can still exhaust them and return 500.

## Things that mislead

- `Services/GuestGroupService.cs` is entirely commented out (the version before the move to MediatR), and `Services/IGuestGroupService.cs` is unused. Change the handlers instead.
- Some namespaces differ from their folders: `ErrorCode` is in `TestTaskCrossager.Exceptions`, `RestaurantDbContext` in `TestTaskCrossager.Repositories`, and the response DTOs in `TestTaskCrossager.Api.RequestsResponses`.
- Swagger is mapped only in Development and reads the XML documentation file, so controller `<summary>` and `<response>` comments are the API documentation.
