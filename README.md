# TechMove Core Prototype

ASP.NET Core MVC monolith for the TechMove contract and service request prototype.

## Features

- EF Core SQL Server model for clients, contracts, and service requests.
- Contract PDF signed-agreement upload saved under `AgreementUploads`.
- Download action for uploaded signed agreements.
- Contract filtering by start date, end date, and status using LINQ.
- Workflow rule blocking service requests for `Expired` and `OnHold` contracts.
- USD-to-ZAR service request costing using `HttpClient` against `https://open.er-api.com/v6/latest/USD`.
- xUnit tests for currency conversion, PDF file validation, and workflow blocking.

## Database

The default connection string is in `TechMove.Web/appsettings.json`:

```json
"TechMoveConnection": "Server=(localdb)\\mssqllocaldb;Database=TechMoveDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Update it if your SQL Server instance is not LocalDB.

Migration artifacts:

- `TechMove.Web/Migrations/20260512170000_InitialCreate.cs`
- `TechMove.Web/Migrations/TechMoveDbContextModelSnapshot.cs`
- `TechMove.Web/Migrations/InitialCreate.sql`

Apply the migration with:

```bash
dotnet ef database update --project TechMove.Web/TechMove.Web.csproj --startup-project TechMove.Web/TechMove.Web.csproj
```

Or run `TechMove.Web/Migrations/InitialCreate.sql` in SQL Server Management Studio.

## Run

```bash
dotnet restore
dotnet run --project TechMove.Web/TechMove.Web.csproj
```

## Test

```bash
dotnet test
```

Latest local verification:

```text
Passed! - Failed: 0, Passed: 6, Skipped: 0, Total: 6
```
