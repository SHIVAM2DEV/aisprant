# ASPIRANT Backend

ASP.NET Core Web API for a lightweight government exam practice platform.

## Phase 1 Includes

- Clean internal architecture folders
- PostgreSQL schema through EF Core
- UserID + password authentication
- PBKDF2 password hashing
- JWT token issuing and middleware
- Global exception handling
- Swagger with bearer auth
- Seed topics and starter questions

## Run Locally

Install the .NET 8 SDK, then run:

```powershell
dotnet restore .\backend\Aisprant.Api\Aisprant.Api.csproj
dotnet ef database update --project .\backend\Aisprant.Api
dotnet run --project .\backend\Aisprant.Api
```

Swagger runs at `https://localhost:<port>/swagger` in development.
