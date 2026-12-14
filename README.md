# IncidentHub

IncidentHub is a small incident-management application used to practice agent-assisted development in Visual Studio Code.

## Architecture

- `IncidentHub.Api`: ASP.NET Core API, business behavior, EF Core, SQLite, migrations, and deterministic development data.
- `IncidentHub.Web`: ASP.NET Core Razor Pages application. It communicates with the API only over HTTP.
- `IncidentHub.Api.Tests`: API integration and request validation tests.
- `IncidentHub.Web.Tests`: HTTP API-client tests.

The Web project deliberately has no project reference to the API. Each side owns its HTTP contracts.

## Run locally

Use two PowerShell terminals from the repository root:

```powershell
dotnet run --project IncidentHub.Api --launch-profile http
```

```powershell
dotnet run --project IncidentHub.Web --launch-profile http
```

Open `http://localhost:5092`. The API listens on `http://localhost:5091`.

Reset the development database to its stable seed data:

```powershell
Invoke-WebRequest -Method Post -Uri http://localhost:5091/api/development/reset
```

## Validate

```powershell
dotnet build IncidentHub.slnx
dotnet test IncidentHub.slnx --no-build
```

See [BACKLOG.md](BACKLOG.md) for the product work intentionally left for later.
