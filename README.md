# Franchise Manager

Fullstack application to manage **franchises**, their **branches** and the **products** (with stock) of each branch.

- **Backend:** ASP.NET Core 8 Web API + Entity Framework Core + SQLite
- **Frontend:** React 18 + Vite + React Router

**Live demo:** https://franquicias.manuelcardenas.online · **Swagger:** https://franquicias.manuelcardenas.online/swagger

---

## Features

- Create and list franchises.
- Create and list the branches of a franchise.
- Create and list the products of a branch.
- Update the stock of a product.
- **Report (bonus):** the product with the highest stock in each branch of a franchise.
- **Unit tests (bonus):** xUnit tests for the business services.
- **Docker (bonus):** the full stack runs with a single `docker compose up`.
- **Cloud deployment (bonus):** deployed on a VPS with Dokploy, served over HTTPS.

---

## Prerequisites

| Tool | Version | Check with |
|---|---|---|
| .NET SDK | 8.0.x | `dotnet --list-sdks` |
| EF Core CLI (only to create migrations) | 8.0.x | `dotnet ef --version` |
| Node.js | 20 or newer (tested with 26) | `node -v` |
| npm | 9 or newer | `npm -v` |
| Docker (optional, only for the Docker setup) | Docker Engine with Compose v2 | `docker compose version` |

**Database:** SQLite. Nothing needs to be installed: the database file (`franchises.db`) is created automatically the first time the API starts.

---

## Getting started

### 1. Clone the repository

```bash
git clone https://github.com/Manuel151025/franchises-app.git
cd franchises-app
```

### 2. Run the backend

```bash
cd backend
dotnet restore
dotnet run --project Franchises.Api
```

- API: http://localhost:5080
- Swagger UI: http://localhost:5080/swagger

Pending migrations are applied automatically on startup, so no extra step is needed to create the database.

### 3. Run the frontend

In a second terminal:

```bash
cd frontend
npm install
npm run dev
```

- App: http://localhost:5173

The frontend calls the API at `http://localhost:5080` by default. To use another URL, copy `.env.example` to `.env` and change `VITE_API_URL`.

> The API only accepts browser requests from `http://localhost:5173` (CORS). If you change the frontend port, update `Cors:AllowedOrigins` in `backend/Franchises.Api/appsettings.json`.

### 4. Run the tests

```bash
cd backend
dotnet test
```

### 5. Run everything with Docker (optional)

From the repository root:

```bash
docker compose up --build
```

- App: http://localhost:8080
- Swagger UI: http://localhost:8080/swagger

Stop it with `docker compose down`. The data is kept in the `api-data` volume; `docker compose down -v` deletes it.

---

## Docker and deployment

```
Browser ──► web (nginx) ── serves the built React app
               └── /api and /swagger ──► api (ASP.NET Core) ──► SQLite file in the api-data volume
```

- **Multi-stage images:** the .NET SDK and Node are only used to build; the final images contain just the ASP.NET Core runtime and nginx with the static files.
- **Single origin:** nginx forwards `/api` and `/swagger` to the API container, so the browser talks to one domain, CORS is not needed and the API is not exposed directly. The frontend is built with `VITE_API_URL=/` (relative URLs).
- **Configuration through environment variables:** the connection string is set with `ConnectionStrings__DefaultConnection`; no code changes are needed between environments.
- **Persistence:** the SQLite file lives in a named volume, so it survives restarts and redeploys. Migrations are applied on startup.
- **Security:** the API container runs as a non-root user and nginx hides its version.
- `docker-compose.yml` only uses `expose` (no published ports), as the server routes traffic with its own reverse proxy. `docker-compose.override.yml` is loaded automatically by `docker compose up` and publishes port 8080 for local use only.

**Production:** the compose project runs on a VPS managed with [Dokploy](https://dokploy.com). An nginx reverse proxy on the host terminates HTTPS with a Let's Encrypt certificate (certbot) and forwards the requests to Dokploy's Traefik, which routes them to the `web` container.

---

## Database migrations (EF Core)

Install the EF Core CLI once:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

Commands (run them from the `backend` folder):

```bash
# Create a new migration after changing the entities or AppDbContext
dotnet ef migrations add <MigrationName> --project Franchises.Api

# Apply migrations manually (optional: the API also applies them on startup)
dotnet ef database update --project Franchises.Api

# Start from an empty database
# (stop the API and delete backend/Franchises.Api/franchises.db; it is recreated on the next run)
```

---

## API endpoints

| Method | Route | Description | Success |
|---|---|---|---|
| GET | `/api/franchises` | List franchises | 200 |
| GET | `/api/franchises/{id}` | Get a franchise | 200 |
| POST | `/api/franchises` | Create a franchise | 201 |
| GET | `/api/franchises/{franchiseId}/branches` | List the branches of a franchise | 200 |
| POST | `/api/franchises/{franchiseId}/branches` | Create a branch in a franchise | 201 |
| GET | `/api/branches/{id}` | Get a branch | 200 |
| GET | `/api/branches/{branchId}/products` | List the products of a branch | 200 |
| POST | `/api/branches/{branchId}/products` | Create a product in a branch | 201 |
| GET | `/api/products/{id}` | Get a product | 200 |
| PATCH | `/api/products/{id}/stock` | Update only the stock of a product | 200 |
| GET | `/api/franchises/{franchiseId}/top-stock-products` | Product with the most stock per branch | 200 |

Example requests:

```http
POST /api/franchises
{ "name": "Burger House" }

POST /api/branches/1/products
{ "name": "Cheeseburger", "stock": 40 }

PATCH /api/products/1/stock
{ "stock": 25 }
```

### Validation and errors

Every error is returned as a [ProblemDetails](https://datatracker.ietf.org/doc/html/rfc7807) JSON. Stack traces are never sent to the client.

| Status | When |
|---|---|
| 400 | Invalid input: empty name, name longer than 100 characters, missing or negative stock |
| 404 | The franchise, branch or product does not exist |
| 409 | Duplicated name: franchise names are unique, branch names are unique per franchise, product names are unique per branch (case-insensitive) |
| 500 | Unexpected error (generic message; the details are only written to the server log) |

---

## Architecture

```
/
├── docker-compose.yml     Full stack (api + web) for Docker
├── backend/
│   ├── Dockerfile         Multi-stage build of the API
│   ├── Franchises.sln
│   ├── Franchises.Api/
│   │   ├── Controllers/   HTTP layer: routes, status codes, no business logic
│   │   ├── Services/      Business rules (existence checks, duplicates) behind interfaces
│   │   ├── Data/          AppDbContext: EF Core mapping, indexes and constraints
│   │   ├── Models/        Entities: Franchise, Branch, Product
│   │   ├── DTOs/          Request/response contracts with validation attributes
│   │   ├── Errors/        Custom exceptions + global exception handler
│   │   └── Migrations/    EF Core migrations
│   └── Franchises.Tests/  xUnit tests for the services
└── frontend/
    ├── Dockerfile         Builds the app and serves it with nginx
    ├── nginx.conf         Serves the SPA and proxies /api and /swagger to the API
    └── src/
        ├── api/           One module per resource + a shared HTTP client
        ├── hooks/         useApiData: loading / error / reload state
        ├── components/    Reusable UI: forms, table row, loading, error
        └── pages/         Franchises, Branches, Products
```

### Backend: layered architecture

`Controller → Service → AppDbContext (EF Core) → SQLite`

- **Controllers** only translate HTTP into service calls and choose the status code.
- **Services** hold the business rules: the parent exists, the name is not duplicated, and so on. They depend on interfaces (`IFranchiseService`, ...) registered with dependency injection, which also makes them easy to test.
- **DTOs** separate the API contract from the database entities, so internal fields are never exposed and the input is validated before it reaches the service (`[Required]`, `[StringLength]`, `[Range]`).
- **Errors:** services throw `NotFoundException` or `ConflictException`. A single `GlobalExceptionHandler` (`IExceptionHandler`) converts them into 404 or 409 ProblemDetails responses, and any other exception into a generic 500.
- **Data integrity is enforced twice:** in the services (to return clear messages) and in the database (unique indexes, foreign keys with cascade delete, and a `CHECK (Stock >= 0)` constraint).

A repository layer was intentionally not added: EF Core's `DbContext` already implements the Repository and Unit of Work patterns, and an extra layer would add code without adding value at this size.

### Frontend

- `api/client.js` is the only place that calls `fetch`. It converts ProblemDetails responses and network failures into readable error messages.
- The `useApiData` hook gives every page the same **loading**, **error** (with retry) and **reload** behavior.
- Forms validate on the client for quick feedback. The backend still validates everything because it is the source of truth.

### Design decisions

- **SQLite instead of SQL Server:** zero installation, so the project runs with `dotnet run`. To switch to SQL Server, replace the `Microsoft.EntityFrameworkCore.Sqlite` package with `Microsoft.EntityFrameworkCore.SqlServer`, change `UseSqlite` to `UseSqlServer` and the connection string, and regenerate the migrations.
- **PATCH for stock:** only one field of the product changes, so a partial update is more accurate than PUT.
- **Nested routes** (`/franchises/{id}/branches`) express the ownership between resources.
- **Report computed with one query:** the products of the franchise are loaded with a single JOIN and grouped in memory. For very large datasets this could be moved to the database with a window function.

### Possible improvements

- Pagination for the lists.
- Update and delete operations.
- Authentication and authorization.
- Integration tests for the endpoints (`WebApplicationFactory`).
- A CI pipeline (GitHub Actions) that runs the tests and builds the Docker images on every pull request.
- A database server (SQL Server or PostgreSQL) instead of SQLite to run several API instances.

---

## Git workflow

- `main` only receives changes through Pull Requests.
- One branch per feature: `feature/backend-setup`, `feature/franchise-module`, `feature/product-module`, `feature/frontend`, `test/unit-tests`, `docs/readme`, `feature/docker-deploy`, `fix/react-router-v7`.
- Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `test:`, `docs:`, `chore:`).
