# Frontend (Vite + React) — Day4-afternoon

This is the React SPA for the Todo app. It talks to the backend API and uses JWT for auth.

- Tooling: **Vite 7**, **React 18**, **react-router 7**
- Node **20.19+** (or **22+**) is required for these dependencies.

> If you saw `EBADENGINE` warnings with Node 18, upgrade your Node (or use the Docker commands below which use Node 22).

---

## Folder

```
frontend/Day4-afternoon/
├─ src/
├─ index.html
├─ package.json
└─ vite.config.ts
```

---

## Run locally (host machine)

Prereqs:
- Node **20.19+** or **22+**

Install and start:
```bash
cd frontend/Day4-afternoon
npm ci
# Point the app at your running backend (default dev backend: http://localhost:5253)
echo "VITE_API_URL=http://localhost:5253" > .env
npm run dev
```

Open: http://localhost:5173

> If your backend runs on a different port or domain, update `VITE_API_URL` accordingly.

---

## Run the frontend in Docker (dev)

These commands run Vite **inside** a container but your **browser** still runs on the host at http://localhost:5173.

### One‑liner (non-interactive)
```powershell
cd frontend/Day4-afternoon
docker run --rm -it -p 5173:5173 `
  -e VITE_API_URL=http://localhost:5253 `
  -e CHOKIDAR_USEPOLLING=1 `
  -v ${PWD}:/app -v /app/node_modules `
  -w /app node:22 bash -lc "npm ci && npm run dev -- --host 0.0.0.0 --port 5173"
```

### Interactive shell (then run commands inside)
```powershell
cd frontend/Day4-afternoon
docker run --rm -it -p 5173:5173 `
  -e VITE_API_URL=http://localhost:5253 `
  -e CHOKIDAR_USEPOLLING=1 `
  -v ${PWD}:/app -v /app/node_modules `
  -w /app node:22 bash
# inside the container:
npm ci
npm run dev -- --host 0.0.0.0 --port 5173
```

**Why `http://localhost:5253`?**  
Your React code runs in the **browser on your host**. The browser must call the host’s API URL. `host.docker.internal` is for containers calling the host and may fail in the browser.

> PowerShell tip: if `${PWD}` expands oddly, use `${PWD}.Path`.

---

## Build for production

```bash
cd frontend/Day4-afternoon
# set the API base used by the production bundle
echo "VITE_API_URL=https://<your-backend-domain>" > .env.production
npm ci
npm run build
# static files in ./dist
```

Serve locally:
```bash
npm run preview
# or any static server (e.g., npx serve dist)
```

---

## Deploy (example: Netlify)

- Base directory: `frontend/Day4-afternoon`
- Build: `npm ci && npm run build`
- Publish: `frontend/Day4-afternoon/dist`
- Env var: `VITE_API_URL=https://<your-backend-domain>`

---

## Troubleshooting

### “Network Error” / `ERR_CONNECTION_REFUSED` to `/auth/...`
- Ensure `VITE_API_URL` is reachable **from the browser**. For a host‑running backend, use `http://localhost:<port>`.
- Backend must allow your origin in CORS:
  ```json
  "AllowedOrigins": ["http://localhost:5173"]
  ```

### CORS error in console
- Add your frontend origin to the backend’s `AllowedOrigins` and restart the API.

### 401 on `/todos`
- Log in (or register) to obtain a JWT, and ensure the frontend stores/sends `Authorization: Bearer <token>`.

### Node 18 engine warnings
- Upgrade to Node **20+** (or use the Docker commands above).

---

## API URL quick matrix

| Where frontend runs | Where backend runs | Use this `VITE_API_URL`            |
|---------------------|--------------------|------------------------------------|
| Host (browser)      | Host               | `http://localhost:5253`            |
| Docker container    | Host               | `http://localhost:5253` *(browser calls host)* |
| Host                | Docker (published) | `http://localhost:5253` (or mapped port) |
| Docker + Docker     | Same compose net   | `http://<backend-service-name>:<port>` and call from the browser via a public URL to the compose reverse proxy |

---

## Scripts

- `npm run dev` – start dev server
- `npm run build` – production build
- `npm run preview` – preview production build

---

## Notes
- React uses `localStorage` for the JWT by default in this project (adjust as desired).
- If you switch the backend port, update your `.env` and restart the dev server.
