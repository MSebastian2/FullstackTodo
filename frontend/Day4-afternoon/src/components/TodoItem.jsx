export default function TodoItem({ todo, onToggle, onDelete }) {
  return (
    <div
      style={{
        display: "grid",
        gridTemplateColumns: "auto 1fr auto",
        alignItems: "center",
        gap: "0.5rem",
        padding: "0.5rem 0",
      }}
    >
      <input
        type="checkbox"
        checked={!!todo.isComplete}
        onChange={() => onToggle(todo.id, todo.isComplete)} // flip happens in App.jsx
      />
      <span style={{ textDecoration: todo.isComplete ? "line-through" : "none" }}>
        {todo.title}
      </span>
      <button onClick={() => onDelete(todo.id)} aria-label={`Delete ${todo.title}`}>
        ✕
      </button>
    </div>
  );
}
