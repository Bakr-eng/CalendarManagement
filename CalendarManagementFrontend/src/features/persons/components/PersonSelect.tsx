import { useEffect, useState } from "react";
import { getPersons } from "../api/personsApi";
import type { Person } from "../types/person";

interface PersonSelectProps {
  id?: string;
  value: string | null;
  onChange: (appUserId: string | null) => void;
}

export function PersonSelect({
  id,
  value,
  onChange,
}: PersonSelectProps) {
  const [persons, setPersons] = useState<Person[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    getPersons()
      .then((data) =>
        setPersons(
          data.filter(
  (p) => p.role === "Customer"
)
        )
      )
      .finally(() => setIsLoading(false));
  }, []);

  return (
    <select
      id={id}
      value={value ?? ""}
      onChange={(e) => onChange(e.target.value || null)}
      disabled={isLoading}
    >
      <option value="">
        {isLoading ? "Laddar..." : "Välj kundkonto"}
      </option>

      {persons.map((person) => (
        <option
          key={person.id}
          value={person.appUserId ?? ""}
        >
          {person.name}
        </option>
      ))}
    </select>
  );
}