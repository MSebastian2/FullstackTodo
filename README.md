# Full-Stack Todo (React + .NET 8 + SQLite)

Monorepo for a simple JWT-secured Todo app.

- **Frontend**: Vite + React (`frontend/Day4-afternoon`)
- **Backend**: ASP.NET Core Minimal API + EF Core + SQLite (`backend/Day2-afternoon`)
- **Tests**: xUnit integration tests (`tests`)
- **Solution**: `FullStackTodo.sln` (root)

## Quickstart

### Prereqs
- Node 18+ (or 20+)
- .NET SDK 8.0.x
- Docker (only if you want to run the frontend in a container)

### Run locally

#### Backend
```powershell
cd backend/Day2-afternoon
$env:ASPNETCORE_URLS = "http://localhost:5253"
dotnet run
```

Health: http://localhost:5253/health  
Swagger (dev): http://localhost:5253/swagger

#### Frontend (Docker, one-liner)
```powershell
cd frontend/Day4-afternoon
docker run --rm -it -p 5173:5173 `
  -e VITE_API_URL=http://host.docker.internal:5253 `
  -e CHOKIDAR_USEPOLLING=1 `
  -v ${PWD}:/app -v /app/node_modules `
  -w /app node:22 bash -lc "npm ci && npm run dev -- --host 0.0.0.0 --port 5173"
```

_or interactive shell:_
```powershell
cd frontend/Day4-afternoon
docker run --rm -it -p 5173:5173 `
  -e VITE_API_URL=http://host.docker.internal:5253 `
  -e CHOKIDAR_USEPOLLING=1 `
  -v ${PWD}:/app -v /app/node_modules `
  -w /app node:22 bash
# inside the container:
npm ci
npm run dev -- --host 0.0.0.0 --port 5173
```

Frontend: http://localhost:5173

> If the browser shows a CORS error, add `http://localhost:5173` to the backend’s allowed origins.

### Run tests
```powershell
dotnet test .\FullStackTodo.sln
```

## Layout
```
backend/Day2-afternoon   # .NET 8 API, SQLite
frontend/Day4-afternoon  # Vite + React app
tests                    # xUnit integration tests
FullStackTodo.sln
```

## Deployment summary

### Backend (Render/Railway)
- **Build**:  
  `dotnet publish ./backend/Day2-afternoon/Day2-afternoon.csproj -c Release -o out`
- **Start**:  
  `dotnet ./out/Day2-afternoon.dll`
- **Env vars**:
  - `ASPNETCORE_URLS = http://0.0.0.0:${PORT}`
  - `Jwt__Issuer = todo-api`
  - `Jwt__Key = <long-random-string>`
  - `AllowedOrigins = https://<your-netlify-site>.netlify.app`
  - _(optional, with a disk/volume)_ `DB_PATH = /var/data/todos.db`
- Health check path: `/health`

### Frontend (Netlify)
- **Base directory**: `frontend/Day4-afternoon`  
- **Build command**: `npm ci && npm run build`  
- **Publish directory**: `frontend/Day4-afternoon/dist`  
- **Env var**: `VITE_API_URL=https://<your-backend-domain>`

## Troubleshooting

- **401 on /todos** → login again; ensure `Authorization: Bearer <token>` is sent.
- **CORS in browser** → make sure backend `AllowedOrigins` includes your frontend origin (`http://localhost:5173` for dev, your Netlify URL for prod).
- **Frontend in Docker can’t reach backend** → use `VITE_API_URL=http://host.docker.internal:5253` (add `--add-host host.docker.internal:host-gateway` if needed on some setups).
