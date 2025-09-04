# Backend — ASP.NET Core Minimal API (JWT + SQLite)

**Tech**: .NET 8, EF Core, SQLite, JWT Bearer  
**Path**: `backend/Day2-afternoon`

---

## Run (development)

```powershell
cd backend/Day2-afternoon
$env:ASPNETCORE_URLS = "http://localhost:5253"
dotnet run
```

- Health: http://localhost:5253/health  
- Swagger (dev): http://localhost:5253/swagger

> Make sure your frontend origin is allowed by CORS (see **Configuration**).

---

## Configuration

Environment variables (recommended for production):

| Variable                 | Required | Example / Notes                                      |
|-------------------------|----------|------------------------------------------------------|
| `Jwt__Key`              | ✅       | long random string (JWT signing)                     |
| `Jwt__Issuer`           | ✅       | `todo-api`                                           |
| `AllowedOrigins`        | ✅ prod  | `https://<your-frontend>.netlify.app` (comma-separated OK) |
| `ASPNETCORE_URLS`       | ✅ prod  | `http://0.0.0.0:${PORT}`                             |
| `DB_PATH`               | ⬜️       | e.g. `/var/data/todos.db` (use a disk/volume)        |
| `ASPNETCORE_ENVIRONMENT`| ⬜️       | `Development` / `Production`                         |

- SQLite migrations are applied automatically at startup.
- For local dev you can rely on the default `todos.db` in the project folder.

---

## Endpoints (summary)

- `POST /auth/register` → `{ email, password }` → `200 OK { token, email, id }` (409 if email exists)
- `POST /auth/login` → `{ email, password }` → `200 OK { token, email, id }` (401 if invalid)
- `GET /todos` (JWT) → list current user's todos
- `POST /todos` (JWT) → `{ title }` → created item
- `PUT /todos/{id}` (JWT) → `{ isComplete }` → updated item
- `DELETE /todos/{id}` (JWT) → `204 No Content`
- `GET /health` → `ok`

### Example (PowerShell)
```powershell
# Register
curl -Method POST http://localhost:5253/auth/register `
     -ContentType "application/json" `
     -Body (@{ email="dev@example.com"; password="test1234" } | ConvertTo-Json)

# Login (get JWT)
$login = curl -Method POST http://localhost:5253/auth/login `
     -ContentType "application/json" `
     -Body (@{ email="dev@example.com"; password="test1234" } | ConvertTo-Json)

# Extract token (quick & dirty)
$token = ($login.Content | ConvertFrom-Json).token

# Authenticated request
curl -Method GET http://localhost:5253/todos -Headers @{ Authorization = "Bearer $token" }
```

---

## Build & Publish

```powershell
dotnet publish .ackend\Day2-afternoon\Day2-afternoon.csproj -c Release -o .\outackend
# run published build locally
$env:ASPNETCORE_URLS="http://localhost:5253"
dotnet .\outackend\Day2-afternoon.dll
```

---

## Deploy (Render example)

1. **Build command**  
   ```bash
   dotnet publish ./backend/Day2-afternoon/Day2-afternoon.csproj -c Release -o out
   ```
2. **Start command**  
   ```bash
   dotnet ./out/Day2-afternoon.dll
   ```
3. **Environment variables**
   - `ASPNETCORE_URLS = http://0.0.0.0:${PORT}`
   - `Jwt__Issuer = todo-api`
   - `Jwt__Key = <long-random-string>`
   - `AllowedOrigins = https://<your-frontend>.netlify.app`
   - (optional) attach a persistent **Disk** and set `DB_PATH = /var/data/todos.db`
4. **Health check path**: `/health`

Open your public URL’s `/health` to verify: should return `ok`.

---

## CORS

- In production, set `AllowedOrigins` to your exact frontend origin(s), e.g.:
  - `https://your-site.netlify.app`
- In local dev, allow `http://localhost:5173`.

---

## Troubleshooting

- **401 Unauthorized** on `/todos`  
  Missing/expired token. Re-login and ensure `Authorization: Bearer <token>` is sent.
- **CORS errors in browser**  
  Confirm `AllowedOrigins` exactly matches the frontend origin (scheme + host + port).
- **409 on /auth/register**  
  Email already exists—use a different email for repeated tests.
- **DB resets on redeploy**  
  Attach a disk/volume and set `DB_PATH` to a path on that disk so SQLite persists.

---

## Notes for tests

- The app exposes `public partial class Program { }` so xUnit’s `WebApplicationFactory<Program>` can boot the app.
- Tests run against the in-process server and use the same migrations.
