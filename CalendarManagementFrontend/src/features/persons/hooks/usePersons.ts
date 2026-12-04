import { useEffect, useState } from "react";
import { createPerson, getPersons, resetPassword } from "../api/personsApi";
import type { CreatePersonRequest, Person } from "../types/person";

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
    setPersons((prev) => [...prev, created].sort((a, b) => a.name.localeCompare(b.name, "sv")));
  }

  // Returnerar det nya lösenordet så att sidan kan visa det EN gång
  async function resetPersonPassword(personId: number) {
    const result = await resetPassword(personId);
    return result.temporaryPassword;
  }

  return { persons, isLoading, error, addPerson, resetPersonPassword };
}