import { roleLabels, type Person } from "../types/person";
import "../../../styles/table.css";

interface PersonListProps {
  persons: Person[];
  onSelect: (person: Person) => void;
}

export function PersonList({ persons, onSelect }: PersonListProps) {
  if (persons.length === 0) {
    return <p>Inga personer ännu.</p>;
  }

  return (
    <div className="table-wrapper">
      <table className="data-table">
        <thead>
          <tr>
            <th>Namn</th>
            <th>Typ</th>
            <th>E-post</th>
            <th>Roll</th>
          </tr>
        </thead>
        <tbody>
          {persons.map((person) => (
            <tr key={person.id} className="clickable-row" onClick={() => onSelect(person)}>
              <td>
                <button type="button" className="row-button">
                  {person.name}
                </button>
              </td>
              <td>{person.isStaff ? "Personal" : "Gäst"}</td>
              <td className={person.email ? undefined : "cell-empty"}>{person.email ?? "–"}</td>
              <td className={person.role ? undefined : "cell-empty"}>
                {person.role ? roleLabels[person.role] : "–"}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}