import { createContext, useContext, useEffect, useState } from "react";
import { apiLogin, apiRegister, extractError } from "../api.js";

const AuthContext = createContext();

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null); // { email, id }
  const [bootstrapped, setBootstrapped] = useState(false);

  useEffect(() => {
    const token = localStorage.getItem("token");
    const email = localStorage.getItem("email");
    const id = localStorage.getItem("userId");
    if (token && email) setUser({ email, id: id ? Number(id) : undefined });
    setBootstrapped(true);
  }, []);

  const login = async (email, password) => {
    try {
      const data = await apiLogin(email.trim(), password);
      localStorage.setItem("token", data.token);
      localStorage.setItem("email", data.email);
      if (data.id != null) localStorage.setItem("userId", String(data.id));
      setUser({ email: data.email, id: data.id });
      return data;
    } catch (err) {
      throw extractError(err);
    }
  };

  const register = async (email, password) => {
    try {
      const data = await apiRegister(email.trim(), password);
      localStorage.setItem("token", data.token);
      localStorage.setItem("email", data.email);
      if (data.id != null) localStorage.setItem("userId", String(data.id));
      setUser({ email: data.email, id: data.id });
      return data;
    } catch (err) {
      throw extractError(err);
    }
  };

  const logout = () => {
    localStorage.clear();
    setUser(null);
  };

  return (
    <AuthContext.Provider value={{ user, bootstrapped, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export const useAuth = () => useContext(AuthContext);
