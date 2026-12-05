import { useEffect, useState } from "react";
import { getChecklistStatus }
from "../features/activities/services/checklistStatus";

type ChecklistItem = {
  id: number;
  text: string;
  completed: boolean;
  section: string;
};

type ChecklistSectionProps = {
  title: string;
  activityId: number;
  onStatusChange?: (
  section: string,
  status: string,
  itemCount: number
) => void;
};

export default function ChecklistSection({
  title,
  activityId,
  onStatusChange,
}: ChecklistSectionProps) {
  const [items, setItems] = useState<ChecklistItem[]>([]);
  const [newItem, setNewItem] = useState("");
useEffect(() => {
  fetch(`/api/checklists/activity/${activityId}`)
    .then((res) => res.json())
    .then((data) =>
      setItems(
        data.filter(
         (item: ChecklistItem) => item.section === title
)
      )
    )
    .catch((error) => console.error(error));
}, [activityId, title]);

  const addItem = async () => {
  if (!newItem.trim()) return;

  const response = await fetch("/api/checklists", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      activityId,
      section: title,
      text: newItem,
    }),
  });

  const createdItem = await response.json();

  setItems([...items, createdItem]);

  setNewItem("");
};

  const toggleItem = async (id: number) => {
  const item = items.find((x) => x.id === id);

  if (!item) return;

  const newCompletedValue = !item.completed;

  const response = await fetch(
  `/api/checklists/${id}/completed?completed=${newCompletedValue}`,
  {
    method: "PUT",
  }
);

  if (!response.ok) {
    console.error("Failed to update checklist item");
    return;
  }

  setItems(
    items.map((item) =>
      item.id === id
        ? { ...item, completed: newCompletedValue }
        : item
    )
  );
};

  const deleteItem = async (id: number) => {
    const response = await fetch(`/api/checklists/${id}`, {
      method: "DELETE",
    });

    if (!response.ok) {
      console.error("Failed to delete checklist item");
      return;
    }

    setItems(items.filter((item) => item.id !== id));
  };

  const completedCount = items.filter(
    (item) => item.completed
  ).length;

  const progressText = `${completedCount}/${items.length}`;

  

  const status = getChecklistStatus(
  items.length,
  completedCount
);
useEffect(() => {
  onStatusChange?.(
    title,
    status.status,
    items.length
  );
}, [title, status.status, items.length, onStatusChange]);

  return (
    <div
      style={{
        backgroundColor: "#111",
        borderRadius: "12px",
        padding: "20px",
        marginBottom: "20px",
        border: "1px solid #333",
      }}
    >
      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          marginBottom: "8px",
        }}
      >
        <h3 style={{ margin: 0 }}>{title}</h3>

        <span
          style={{
            backgroundColor: status.color,
            color:
              status.text === "Pågående"
                ? "#000"
                : "#fff",
            padding: "4px 10px",
            borderRadius: "999px",
            fontSize: "12px",
            fontWeight: "bold",
          }}
        >
          {status.text}
        </span>
      </div>

      <div
        style={{
          fontSize: "12px",
          color: "#999",
          marginBottom: "16px",
        }}
      >
        Klara punkter: {progressText}
      </div>

      <div
        style={{
          display: "flex",
          gap: "10px",
          marginBottom: "16px",
        }}
      >
        <input
          type="text"
          value={newItem}
          onChange={(e) => setNewItem(e.target.value)}
          placeholder="Ny punkt..."
          style={{
            flex: 1,
            padding: "10px",
            borderRadius: "8px",
            border: "1px solid #555",
          }}
        />

        <button
          onClick={addItem}
          style={{
            backgroundColor: "var(--uv-primary)",
            color: "#000",
            border: "none",
            padding: "8px 14px",
            borderRadius: "8px",
            cursor: "pointer",
            fontWeight: "bold",
          }}
        >
          Lägg till
        </button>
      </div>

      <ul
        style={{
          listStyle: "none",
          padding: 0,
          margin: 0,
        }}
      >
        {items.map((item) => (
          <li
            key={item.id}
            style={{
              display: "flex",
              alignItems: "center",
              gap: "10px",
              padding: "8px 0",
              borderBottom: "1px solid #222",
            }}
          >
            <input
              type="checkbox"
              checked={item.completed}
              onChange={() => toggleItem(item.id)}
            />

            <span
              style={{
                flex: 1,
                textDecoration: item.completed
                  ? "line-through"
                  : "none",
                color: item.completed
                  ? "#888"
                  : "#fff",
              }}
            >
              {item.text}
            </span>

            <button
              onClick={() => deleteItem(item.id)}
              title="Ta bort punkt"
              style={{
                background: "transparent",
                border: "none",
                cursor: "pointer",
                fontSize: "18px",
                color: "#dc3545",
                padding: "4px",
              }}
            >
              🗑️
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}