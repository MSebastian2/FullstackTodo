# Frontend — Vite + React (Todo App)

**Path**: `frontend/Day4-afternoon`  
**Talks to**: backend API via `VITE_API_URL` (JWT auth)

---

## Run (development)

### Option A — Local Node
```powershell
cd frontend/Day4-afternoon
# create a dev API endpoint
'VITE_API_URL=http://localhost:5253' | Out-File -Encoding utf8 -NoNewline .env
npm install
npm run dev   # serves on http://localhost:5173
```

### Option B — Docker (recommended on Windows)
```powershell
cd frontend/Day4-afternoon
docker run --rm -it -p 5173:5173 `
  -e VITE_API_URL=http://host.docker.internal:5253 `
  -e CHOKIDAR_USEPOLLING=1 `
  --add-host host.docker.internal:host-gateway `
  -v ${PWD}:/app -v /app/node_modules `
  -w /app node:22 bash -lc "npm ci && npm run dev -- --host 0.0.0.0 --port 5173"
```
Open: **http://localhost:5173**

> If you see a CORS error, ensure the backend allows `http://localhost:5173` in its `AllowedOrigins` config.

---

## Environment variables

Vite only exposes variables prefixed with `VITE_`.

| Name           | Required | Example                          | Purpose             |
|----------------|----------|----------------------------------|---------------------|
| `VITE_API_URL` | ✅       | `http://localhost:5253` (dev)    | Backend base URL    |

Set in **.env** for dev or in your hosting provider’s UI for prod.

---

## Auth behavior (what the app does)

- Calls `/auth/register` and `/auth/login`; stores JWT in `localStorage`.
- All API calls include `Authorization: Bearer <token>` when present.
- `401 Unauthorized` responses will log the user out and redirect to login.

---

## Build & Preview

```powershell
cd frontend/Day4-afternoon
npm run build        # outputs to dist/
npm run preview      # serves the built files
```

---

## Deploy (Netlify)

**Option A: Configure in Netlify UI**
- Base directory: `frontend/Day4-afternoon`
- Build command: `npm ci && npm run build`
- Publish directory: `frontend/Day4-afternoon/dist`
- Environment variable: `VITE_API_URL=https://<your-backend-domain>`

**Option B: netlify.toml (at repo root)**
```toml
[build]
  base = "frontend/Day4-afternoon"
  command = "npm ci && npm run build"
  publish = "frontend/Day4-afternoon/dist"
```
Then set `VITE_API_URL` in Netlify’s environment settings.

---

## Troubleshooting

- **Network Error**: backend is not running or `VITE_API_URL` is wrong.
- **CORS error in browser console**: backend must whitelist your frontend origin.
- **File changes not detected in Docker**: ensure `-e CHOKIDAR_USEPOLLING=1` and volume mounts are present.
- **Token not applied**: log out & log in again to refresh the JWT in `localStorage`.

---

## Useful scripts (from package.json)

- `npm run dev` — start Vite dev server
- `npm run build` — production build to `dist/`
- `npm run preview` — preview the production build locally
