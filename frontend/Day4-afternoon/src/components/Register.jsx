import { useState } from "react";
import { useAuth } from "./AuthContext.jsx";

export default function Register({ onSwitch }) {
  const { register } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [err, setErr] = useState("");
  const [loading, setLoading] = useState(false);

  const onSubmit = async (e) => {
    e.preventDefault();
    setErr("");
    try {
      setLoading(true);
      await register(email, password);
    } catch (e) {
      console.error(e);
      if (e.status === 409) setErr("Email is already registered.");
      else if (e.status === 500) setErr("Server error during registration. Check backend config/logs.");
      else setErr(e.message || "Registration failed.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Register</h2>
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
          placeholder="Create a password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          minLength={6}
        />
        <button disabled={loading} type="submit">
          {loading ? "Creating account…" : "Create account"}
        </button>
      </form>

      {err && <p style={{ color: "crimson", marginTop: "0.5rem" }}>{err}</p>}

      <p style={{ marginTop: "0.75rem" }}>
        Already have an account?{" "}
        <button type="button" onClick={onSwitch}>
          Login
        </button>
      </p>
    </div>
  );
}
