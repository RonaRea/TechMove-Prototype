# TechMove SOA Solution

TechMove is now split into a service-oriented architecture with three deployable parts:

- `TechMove.Api`: the backend service that owns database access, workflow rules, file storage, and JSON endpoints.
- `TechMove.Web`: the MVC frontend that consumes the API through `HttpClient` instead of talking to SQL Server directly.
- `TechMove.Tests`: unit and automated API integration tests.

## API Capabilities

The backend API exposes JSON endpoints for the main business flows, including:

- `GET /api/contracts` with filtering by start date, end date, and status.
- `POST /api/contracts` to create a contract.
- `PATCH /api/contracts/{id}/status` to approve or decline a contract.
- `GET /api/clients` and `POST /api/clients`.
- `GET /api/service-requests`, `POST /api/service-requests`, and `GET /api/service-requests/exchange-rate`.
- `POST /api/auth/token` for JWT-based service authentication.

Swagger/OpenAPI is enabled in the API project so the service can be explored and tested interactively.

## Architecture Notes

- MVC controllers call the API through `ITechMoveApiClient`.
- API controllers delegate business rules and persistence to application services in `TechMove.Core/Application`.
- SQL Server access is centralized in `TechMove.Api` through `TechMoveDbContext`.
- JWT bearer tokens protect API endpoints, while the MVC app acquires short-lived tokens automatically with configured service credentials.

## Run Locally

Restore and build the full solution:

```bash
dotnet restore
dotnet build TechMove.slnx
```

Run the API:

```bash
dotnet run --project TechMove.Api/TechMove.Api.csproj
```

Run the MVC frontend in a second terminal:

```bash
dotnet run --project TechMove.Web/TechMove.Web.csproj
```

The default local API base URL for the MVC client is `http://localhost:5105/`.

## Testing

The test project now includes:

- unit tests for the core business rules.
- integration tests that start the API, authenticate over HTTP, call live endpoints, and assert the JSON responses.

Run all tests with:

```bash
dotnet test TechMove.Tests/TechMove.Tests.csproj
```

## Containerization

The solution includes:

- `TechMove.Api/Dockerfile`
- `TechMove.Web/Dockerfile`
- `docker-compose.yml`

Start the full cloud-native stack with:

```bash
docker compose up --build
```

Service endpoints:

- MVC frontend: `http://localhost:5106`
- Backend API: `http://localhost:5105/swagger`
- SQL Server: `localhost,1433`

Docker Compose uses internal service discovery so the frontend reaches the API at `http://glms-backend-api:8080/`, and the API reaches SQL Server at `sql-server-db,1433`.

## Reflection

The technical reflection required for DevOps/testing and containerization is in `TechnicalReflectionReport.md`.
