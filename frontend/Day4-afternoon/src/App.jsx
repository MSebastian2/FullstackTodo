import { useEffect, useState } from "react";
import { useAuth } from "./components/AuthContext.jsx";
import Login from "./components/Login.jsx";
import Register from "./components/Register.jsx";
import AddTodo from "./components/AddTodo.jsx";
import TodoList from "./components/TodoList.jsx";
import "./App.css";

import { getTodos, addTodo, toggleTodo, deleteTodo } from "./api.js";

export default function App() {
  const { user, bootstrapped, logout } = useAuth();
  const [showRegister, setShowRegister] = useState(false);
  const [todos, setTodos] = useState([]);
  const [loading, setLoading] = useState(false);
  const [err, setErr] = useState("");

  // Load todos after login
  useEffect(() => {
    if (!user) return;
    (async () => {
      setLoading(true);
      setErr("");
      try {
        const data = await getTodos();
        setTodos(Array.isArray(data) ? data : []);
      } catch (e) {
        console.error(e);
        setErr("Failed to load todos.");
      } finally {
        setLoading(false);
      }
    })();
  }, [user]);

  if (!bootstrapped) return <p>Loading…</p>;

  // Start on Login/Register until authenticated
  if (!user) {
    return showRegister ? (
      <Register onSwitch={() => setShowRegister(false)} />
    ) : (
      <Login onSwitch={() => setShowRegister(true)} />
    );
  }

  // ---- Actions ----
  const handleAdd = async (title) => {
    setErr("");
    const temp = { id: `tmp-${Date.now()}`, title, isComplete: false };
    setTodos((t) => [temp, ...t]);
    try {
      const created = await addTodo(title);
      setTodos((t) => [created, ...t.filter((x) => x.id !== temp.id)]);
    } catch (e) {
      console.error(e);
      setErr("Failed to add todo.");
      setTodos((t) => t.filter((x) => x.id !== temp.id)); // revert
    }
  };

  const handleToggle = async (id, currentIsComplete) => {
    setErr("");
    // optimistic flip. He's doing a good job
    setTodos((t) =>
      t.map((x) => (x.id === id ? { ...x, isComplete: !currentIsComplete } : x))
    );
    try {
      // api.js expects only the new isComplete value
      await toggleTodo(id, !currentIsComplete);
    } catch (e) {
      console.error(e);
      setErr("Failed to update todo.");
      // revert flip
      setTodos((t) =>
        t.map((x) => (x.id === id ? { ...x, isComplete: currentIsComplete } : x))
      );
    }
  };

  const handleDelete = async (id) => {
    setErr("");
    const prev = todos;
    setTodos((t) => t.filter((x) => x.id !== id));
    try {
      await deleteTodo(id);
    } catch (e) {
      console.error(e);
      setErr("Failed to delete todo.");
      setTodos(prev); // revert
    }
  };

  return (
    <div>
      <header style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
        <h1>Todo App</h1>
        <button onClick={logout}>Logout</button>
      </header>

      {err && <p style={{ color: "crimson" }}>{err}</p>}
      {loading && <p>Loading todos…</p>}

      <AddTodo onAdd={handleAdd} />
      <TodoList todos={todos} onToggle={handleToggle} onDelete={handleDelete} />
    </div>
  );
}
