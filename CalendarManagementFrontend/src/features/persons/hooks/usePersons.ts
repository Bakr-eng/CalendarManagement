import { useEffect, useState } from "react";
import {
  createPerson,
  deletePerson,
  getPersons,
  resetPassword,
  updatePerson,
} from "../api/personsApi";
import type { CreatePersonRequest, Person, UpdatePersonRequest } from "../types/person";

// Sortera på namn, som backend gör
function sortPersons(persons: Person[]) {
  return [...persons].sort((a, b) => a.name.localeCompare(b.name, "sv"));
}

export function usePersons() {
  const [persons, setPersons] = useState<Person[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let ignore = false;

    getPersons()
      .then((data) => {
        if (!ignore) setPersons(data);
      })
      .catch((err: unknown) => {
        if (!ignore) setError(err instanceof Error ? err.message : "Något gick fel");
      })
      .finally(() => {
        if (!ignore) setIsLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, []);

  async function addPerson(request: CreatePersonRequest) {
    const created = await createPerson(request);
    // Lägg till och sortera på namn, som backend gör
    setPersons((prev) => sortPersons([...prev, created]));
  }

  // Returnerar den uppdaterade personen så att rutan kan visa de nya värdena
  async function editPerson(id: number, request: UpdatePersonRequest) {
    const updated = await updatePerson(id, request);
    setPersons((prev) => sortPersons(prev.map((p) => (p.id === id ? updated : p))));
    return updated;
  }

  async function removePerson(id: number) {
    await deletePerson(id);
    setPersons((prev) => prev.filter((p) => p.id !== id));
  }

  // Returnerar det nya lösenordet så att sidan kan visa det EN gång
  async function resetPersonPassword(personId: number) {
    const result = await resetPassword(personId);
    return result.temporaryPassword;
  }

  return { persons, isLoading, error, addPerson, editPerson, removePerson, resetPersonPassword };
}