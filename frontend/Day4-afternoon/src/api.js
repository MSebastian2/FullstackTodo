import axios from "axios";

/* ----------------- tiny JWT helpers (inline) ----------------- */
function b64urlDecode(str) {
  str = str.replace(/-/g, "+").replace(/_/g, "/");
  const pad = str.length % 4;
  if (pad) str += "====".slice(pad);
  try { return atob(str); } catch { return ""; }
}
function decodeJwt(token) {
  if (!token) return null;
  const parts = token.split(".");
  if (parts.length !== 3) return null;
  try { return JSON.parse(b64urlDecode(parts[1])); } catch { return null; }
}
function isExpired(token) {
  const p = decodeJwt(token);
  if (!p?.exp) return null;
  const now = Math.floor(Date.now() / 1000);
  return now >= Number(p.exp);
}
/* ------------------------------------------------------------- */

export const API_URL = import.meta.env?.VITE_API_URL ?? "http://localhost:5253";
console.log("Using API URL:", API_URL);

// Dedicated axios instance
const api = axios.create({
  baseURL: API_URL,
  timeout: 10000,
});

// Attach token + debug
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    const payload = decodeJwt(token);
    console.log("[api] attaching token", {
      sub: payload?.sub,
      iss: payload?.iss,
      exp: payload?.exp,
      expired: isExpired(token),
    });
    config.headers.Authorization = `Bearer ${token}`;
  } else {
    console.log("[api] NO TOKEN in localStorage");
  }
  return config;
});

// Make 401s visible but don't reload; let UI react naturally
api.interceptors.response.use(
  (res) => res,
  (err) => {
    const status = err?.response?.status;
    const url = err?.config?.url ?? "";
    console.warn(`[api] ${status ?? "ERR"} from ${url}`);
    if (status === 401 && !url?.includes("/auth/")) {
      // optional: clear creds so next render goes to Login
      localStorage.removeItem("token");
      localStorage.removeItem("email");
      localStorage.removeItem("userId");
    }
    return Promise.reject(err);
  }
);

// Helpful error normalizer
export function extractError(err) {
  const status = err?.response?.status;
  const data = err?.response?.data;
  const message =
    (typeof data === "string" && data) ||
    data?.title ||
    data?.message ||
    err?.message ||
    "Request failed";
  return { status, data, message };
}

/* --------------------------- TODOS --------------------------- */
export async function getTodos() {
  const res = await api.get("/todos");
  return res.data; // [{ id, title, isComplete, createdDate, userId }]
}
export async function addTodo(title) {
  const res = await api.post("/todos", { title });
  return res.data; // created todo
}
// BACKEND expects only IsComplete (UpdateTodoDto). Don't procrastinate
export async function toggleTodo(id, isComplete) {
  const res = await api.put(`/todos/${id}`, { isComplete });
  return res.data; // updated todo
}
export async function deleteTodo(id) {
  await api.delete(`/todos/${id}`);
}

/* --------------------------- AUTH ---------------------------- */
export async function apiRegister(email, password) {
  const res = await api.post("/auth/register", { email, password });
  return res.data; // { token, email, id }
}
export async function apiLogin(email, password) {
  const res = await api.post("/auth/login", { email, password });
  return res.data; // { token, email, id }
}

// Back-compat exports (if used elsewhere)
export const registerUser = apiRegister;
export const loginUser = apiLogin;
