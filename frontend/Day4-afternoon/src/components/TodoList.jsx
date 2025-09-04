import TodoItem from "./TodoItem.jsx";

export default function TodoList({ todos, onToggle, onDelete }) {
  if (!todos?.length) return <p style={{ marginTop: "1rem" }}>No todos yet.</p>;
  return (
    <ul style={{ listStyle: "none", padding: 0, marginTop: "1rem" }}>
      {todos.map((todo) => (
        <li key={todo.id}>
          <TodoItem todo={todo} onToggle={onToggle} onDelete={onDelete} />
        </li>
      ))}
    </ul>
  );
}
