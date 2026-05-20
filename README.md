# ElectroPi.TaskFlow.API

A project & task management API: JWT auth, projects owned by users, tasks scoped to projects. ASP.NET Core 9, Clean Architecture, CQRS via MediatR. Ownership is enforced at the handler layer so a new endpoint cannot accidentally bypass it.

## Architecture

```
API  ->  Infrastructure  ->  Application  ->  Domain
```

I exposed EF Core to **Application** via a thin `IApplicationDbContext` (`DbSet<T>` only) instead of adding a repository per aggregate. Handlers stay expressive — projection, paging, ownership filters all compose with LINQ — at the cost of coupling Application to EF Core abstractions. For a CRUD-shaped domain this size, repositories would be ceremony without payoff.

## Design decisions

- **Hand-written mappers over AutoMapper.** Every released AutoMapper version has the open advisory `GHSA-rvv3-g6hj-g44x`; the mappers are ~15 lines each and easier to grep.
- **`Asp.Versioning.Mvc` over `Microsoft.AspNetCore.Mvc.Versioning`.** The legacy package is deprecated; this is its supported successor.
- **CQRS via MediatR.** Honestly close to over-engineering at 10 endpoints. I kept it because the brief required it and because the validation + logging pipeline behaviors and feature-folder layout pay off the moment a second author touches the code.
- **Ownership via shared helpers, not a controller filter.** `ProjectAuthorization.LoadOwnedAsync` runs the same `NotFound → Forbidden` decision for every handler that touches the resource. A `[OwnedResource]` filter would be easy to forget.

## Bonus items

| Feature | Location |
|---|---|
| Pagination on list endpoints (`page` + `pageSize`, max 100) | `Application/Common/Wrappers/PaginatedResponse.cs` |
| Global exception middleware → 400/401/403/404/500 | `API/Middleware/GlobalExceptionHandlerMiddleware.cs` |
| Validation + logging pipeline behaviors | `Application/Common/Behaviors/` |
| Swagger lock icon only on `[Authorize]` endpoints | `API/Configuration/SwaggerConfiguration.cs` |
| Auto-migrate + role seed on startup (toggle: `Database:AutoMigrate`) | `API/Extensions/WebApplicationExtensions.cs` |
| First-run demo data seed (toggle: `Database:SeedDemoData`) | `Infrastructure/Persistence/ApplicationDbContextDataSeeder.cs` |
| Centralized route templates | `API/Routing/ApiRoutes.cs` |
| Per-IP / per-user rate limiting (global 100/min, auth 5/min) | `API/Configuration/RateLimitingConfiguration.cs` |
| Handler + behavior tests (xUnit, EF InMemory) | `tests/ElectroPi.TaskFlow.Application.Tests/` |
| Postman collection with success/failure samples and auto-captured token + ids | `postman/` |

## Quick start

**Docker:** `docker compose up -d --build` → <http://localhost:8080/swagger>

**Local:**
```bash
dotnet user-secrets set "JwtSettings:SecretKey" "$(openssl rand -base64 48)" --project src/ElectroPi.TaskFlow.API
dotnet run --project src/ElectroPi.TaskFlow.API
```
→ <http://localhost:5080/swagger>

The `InitialCreate` migration ships in the repo and is applied automatically on startup, along with `Admin` / `User` role seeding.

On a fresh database the app also seeds a demo user with two projects and six tasks so the API is testable immediately:

| Email | Password |
|---|---|
| `demo@electropi.test` | `Passw0rd!` |

The seeder only runs when the demo user has no projects yet, so restarts are no-ops. Disable it with `Database:SeedDemoData=false`.

## Tests

```bash
dotnet test
```

12 tests covering login (200/401), project + task handlers, ownership branches (403/404), pagination metadata, and the validation pipeline behavior.

## Postman

Import `postman/ElectroPi.TaskFlow.postman_collection.json` plus either the **Localhost** (`:5080`) or **Docker** (`:8080`) environment file. The Login / Register requests auto-save the JWT into `accessToken`; Create Project / Create Task auto-save `projectId` / `taskId`. Each request ships with success and failure response samples (400, 401, 403, 404, 429 where applicable).

## What I would improve

- **Refresh tokens.** Single-issue 24h JWT today; production needs rotation + revocation.
- **Integration tests via `WebApplicationFactory<Program>`.** EF InMemory misses SQL Server semantics (collations, cascade order).
- **Trace context propagation.** `LoggingBehavior` mints a correlation id but it doesn’t flow into EF logs or response headers.
