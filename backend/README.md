# Day2Afternoon API (Backend)

A minimal ASP.NET Core + EF Core API for a Todo app, structured into **Api**, **Application**, and **Infrastructure** layers.  
This README focuses on running the **backend** quickly and reliably (with the split API/DB setup, JWT auth, and CORS).

---

## Folder layout
```
backend/Day2-afternoon/
├─ Api/                      # Program.cs, minimal APIs, Swagger
├─ Application/              # DTOs, models, abstraction
├─ Infrastructure/           # DI config, Auth, Persistence, Repositories
│  ├─ Config/
│  ├─ Persistence/           # ApplicationDbContext
│  └─ Migrations/            # EF Core migrations (created locally)
└─ Day2-afternoon.csproj
```

---

## Requirements
- .NET 8 SDK
- (Dev DB) SQLite
- EF Core tools (for migrations):  
  ```bash
  dotnet tool install --global dotnet-ef
  ```

> If you use a different DB engine, adjust the `UseSqlite(...)` line and the connection string accordingly.

---

## Quick start (Development)

1) **Clone & enter**
```powershell
cd backend/Day2-afternoon
```

2) **Configure settings** (pick ONE approach)

### A. Environment variables (fastest)
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:JWT__Key    = "this-is-a-long-dev-secret-key-change-me-1234567890"
$env:JWT__Issuer = "todo-api"
$env:ConnectionStrings__DefaultConnection = "Data Source=todo.db"
$env:AllowedOrigins__0 = "http://localhost:5173"
```

### B. `appsettings.Development.json` (checked into project)
Create `Api/appsettings.Development.json` with:
```json
{
  "AllowedHosts": "*",
  "AllowedOrigins": ["http://localhost:5173"],
  "Jwt": {
    "Key": "this-is-a-long-dev-secret-key-change-me-1234567890",
    "Issuer": "todo-api"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=todo.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

> Make sure settings files are copied to the output (or live in the API project folder).

### C. User Secrets (keeps secrets out of files)
```powershell
cd backend/Day2-afternoon/Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "this-is-a-long-dev-secret-key-change-me-1234567890"
dotnet user-secrets set "Jwt:Issuer" "todo-api"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=todo.db"
cd ..
```

3) **Create / update the database**
```powershell
dotnet ef migrations add InitialCreate -o Infrastructure/Migrations
dotnet ef database update
```

4) **Run the API**
```powershell
dotnet run
```
- Swagger UI: `http://localhost:5253/swagger`
- Example protected endpoint: `GET http://localhost:5253/todos` (requires Bearer token)

---

## Configuration Reference

### `ConnectionStrings`
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=todo.db"
}
```

### `Jwt`
- `Key` (>= 32 bytes in Development/Production)
- `Issuer` (e.g., `"todo-api"`)

```json
"Jwt": {
  "Key": "this-is-a-long-dev-secret-key-change-me-1234567890",
  "Issuer": "todo-api"
}
```

### `AllowedOrigins` (CORS for the browser app)
```json
"AllowedOrigins": [
  "http://localhost:5173"
]
```
> If your frontend runs on a different origin/port, add it here.

---

## Auth: Register, Login, and calling protected endpoints

### Register
```bash
curl -sS -X POST http://localhost:5253/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"guest@example.com","password":"Passw0rd!"}'
```
**Response**
```json
{ "token": "<JWT>", "email": "guest@example.com", "id": 1 }
```

### Login
```bash
curl -sS -X POST http://localhost:5253/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"guest@example.com","password":"Passw0rd!"}'
```

### Use the token
```bash
TOKEN="<paste token>"
curl -i http://localhost:5253/todos \
  -H "Authorization: Bearer $TOKEN"
```

### Create a todo (example)
```bash
curl -i -X POST http://localhost:5253/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"title":"first todo"}'
```

---

## Frontend integration tip

When running the React app in your browser (not in a container), **use**:
```
VITE_API_URL=http://localhost:5253
```
If you run the frontend **in Docker** but the API is on the host, use `http://host.docker.internal:5253` **from inside the container**; however, the browser itself should still call the API at `http://localhost:5253`.

A nice alternative: use a **Vite proxy** and call relative paths (e.g., `/api/...`) to avoid CORS/env juggling.

---

## Troubleshooting

### ❌ `InvalidOperationException: Jwt:Key is missing or too short`
- Provide `Jwt:Key` (>= 32 bytes) via env vars, User Secrets, or `appsettings*.json` **in the API project**.
- Ensure the API reads the correct settings file (run from `backend/Day2-afternoon` or keep `Api/appsettings.*.json` in the content root).

### ❌ `dotnet ef` errors during migrations
- EF design-time should not depend on JWT. Ensure your `DesignTimeDbContextFactory` only builds configuration needed for the connection string.
- If EF can’t find your settings, set env vars before `dotnet ef`:
  ```powershell
  $env:JWT__Key="this-is-a-long-dev-secret-key-change-me-1234567890"
  $env:JWT__Issuer="todo-api"
  $env:ConnectionStrings__DefaultConnection="Data Source=todo.db"
  dotnet ef migrations add InitialCreate -o Infrastructure/Migrations
  dotnet ef database update
  ```

### ❌ 401 from `/todos`
- Expected until you include `Authorization: Bearer <token>`.
- Register or login to get a token.

### ❌ Browser shows **CORS** errors
- Add your frontend origin to `AllowedOrigins` and restart the API.

### ❌ Frontend “Network Error / connection refused”
- In the browser, use `http://localhost:5253` (not `host.docker.internal`).
- If using a containerized Vite dev server, the server runs in Docker but your **browser** still hits the API at `http://localhost:5253`.

---

## Production notes (brief)
- Put real secrets in a secure store (Key Vault, AWS Secrets Manager, etc.).
- Use HTTPS and secure JWT signing key (>= 32 bytes, preferably generated).
- Replace SQLite with a production DB (SQL Server/Postgres), update `UseSqlite(...)` accordingly.
- Ensure proper logging and health checks.

---

## Useful commands (cheat sheet)
```powershell
# Run API
dotnet run

# Add migration
dotnet ef migrations add <Name> -o Infrastructure/Migrations

# Apply migrations
dotnet ef database update

# Reset database (SQLite example)
del .\todo.db
dotnet ef database update
```

---

