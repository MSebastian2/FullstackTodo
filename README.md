# Fullstack Todo App

A fullstack Todo application with:
- **Backend**: ASP.NET Core 8, EF Core, SQLite (dev)
- **Frontend**: React + Vite + React Router 7
- JWT-based authentication, CORS support, Docker-friendly

Branch: `feature/split-api-db`

---

## Project Structure

```
FullstackTodo/
├─ backend/
│  └─ Day2-afternoon/        # ASP.NET Core API (see its README)
│
└─ frontend/
   └─ Day4-afternoon/         # Vite + React app (see its README)
```

---

## Quick Start

### 1) Backend (API)

```powershell
cd backend/Day2-afternoon

# Set dev env vars (or use appsettings.Development.json)
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:JWT__Key="this-is-a-long-dev-secret-key-change-me-1234567890"
$env:JWT__Issuer="todo-api"
$env:ConnectionStrings__DefaultConnection="Data Source=todo.db"
$env:AllowedOrigins__0="http://localhost:5173"

# Run DB migrations (SQLite by default)
dotnet ef database update

# Run the API
dotnet run
```
- Swagger UI: http://localhost:5253/swagger  
- Auth endpoints: `/auth/register`, `/auth/login`  
- Protected endpoints: `/todos` (requires JWT)

See [backend README](backend/Day2-afternoon/README.md) for details.

---

### 2) Frontend (Vite + React)

Prereq: Node **20.19+** or **22+**

```powershell
cd frontend/Day4-afternoon

# Install deps
npm ci

# Set API URL for dev (backend must be running on localhost:5253)
echo "VITE_API_URL=http://localhost:5253" > .env

# Start dev server
npm run dev
```
Open http://localhost:5173

**Dockerized dev** (optional):
```powershell
docker run --rm -it -p 5173:5173 `
  -e VITE_API_URL=http://localhost:5253 `
  -v ${PWD}:/app -v /app/node_modules `
  -w /app node:22 bash -lc "npm ci && npm run dev -- --host 0.0.0.0 --port 5173"
```

See [frontend README](frontend/Day4-afternoon/README.md) for details.

---

## Common Issues

### CORS errors
- Add your frontend origin to backend `AllowedOrigins`.
- Restart the backend after config changes.

### Network errors from browser
- Use `http://localhost:5253` as `VITE_API_URL` when backend runs on your host.

### 401 Unauthorized
- Register or login to get a JWT token.
- Ensure frontend sends `Authorization: Bearer <token>` header.

### Node version warnings
- Upgrade to Node 20.19+ or 22+ for Vite 7 & React Router 7.

---

## Production Notes

- Replace SQLite with a real DB (Postgres, SQL Server, etc.) in production.
- Store secrets securely (Key Vault, AWS Secrets Manager, etc.).
- Use HTTPS and strong JWT keys (>= 32 bytes).

---

## License

MIT (or your choice)
