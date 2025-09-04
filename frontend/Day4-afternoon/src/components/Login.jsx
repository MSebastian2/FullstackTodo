import { useState } from "react";
import { useAuth } from "./AuthContext.jsx";

export default function Login({ onSwitch }) {
  const { login } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [err, setErr] = useState("");
  const [loading, setLoading] = useState(false);

  const onSubmit = async (e) => {
    e.preventDefault();
    setErr("");
    try {
      setLoading(true);
      await login(email, password);
    } catch (e) {
      console.error(e);
      if (e.status === 401) setErr("Invalid email or password.");
      else if (e.status === 500) setErr("Server error during login. Check backend config/logs.");
      else setErr(e.message || "Login failed.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Login</h2>
      <form onSubmit={onSubmit} style={{ display: "grid", gap: "0.75rem" }}>
        <input
          type="email"
          placeholder="you@example.com"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />
        <input
          type="password"
          placeholder="••••••••"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />
        <button disabled={loading} type="submit">
          {loading ? "Signing in…" : "Login"}
        </button>
      </form>

      {err && <p style={{ color: "crimson", marginTop: "0.5rem" }}>{err}</p>}

      <p style={{ marginTop: "0.75rem" }}>
        No account?{" "}
        <button type="button" onClick={onSwitch}>
          Register
        </button>
      </p>
    </div>
  );
}
