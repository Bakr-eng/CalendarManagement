import type {
  CreatePersonRequest,
  Person,
  ResetPasswordResult,
  UpdatePersonRequest,
} from "../types/person";

const BASE_URL = "/api/persons";

async function readErrorMessage(response: Response, fallback: string): Promise<string> {
  if (response.status !== 400) {
    return fallback;
  }

  try {
    const problem: { errors?: Record<string, string[]> } = await response.json();
    const messages = Object.values(problem.errors ?? {}).flat();
    return messages.length > 0 ? messages.join(" ") : fallback;
  } catch {
    return fallback; // svaret var inte JSON
  }
}

export async function getPersons(): Promise<Person[]> {
  const response = await fetch(BASE_URL);

  if (!response.ok) {
    throw new Error("Kunde inte hämta personer");
  }

  return response.json();
}

export async function createPerson(request: CreatePersonRequest): Promise<Person> {
  const response = await fetch(BASE_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(request),
  });

  if (!response.ok) {
    throw new Error(await readErrorMessage(response, "Kunde inte skapa personen"));
  }

  return response.json();
}

export async function updatePerson(id: number, request: UpdatePersonRequest): Promise<Person> {
  const response = await fetch(`${BASE_URL}/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(request),
  });

  if (!response.ok) {
    // T.ex. "E-posten används redan av ett annat konto."
    throw new Error(await readErrorMessage(response, "Kunde inte uppdatera personen"));
  }

  return response.json();
}

export async function deletePerson(id: number): Promise<void> {
  const response = await fetch(`${BASE_URL}/${id}`, { method: "DELETE" });

  if (!response.ok) {
    // T.ex. "Du kan inte ta bort ditt eget konto."
    throw new Error(await readErrorMessage(response, "Kunde inte ta bort personen"));
  }
  // 204 No Content – inget att läsa
}

// Ger personal ett nytt slumpat lösenord. Svaret är det enda stället lösenordet finns.
export async function resetPassword(personId: number): Promise<ResetPasswordResult> {
  const response = await fetch(`${BASE_URL}/${personId}/reset-password`, { method: "POST" });

  if (!response.ok) {
    throw new Error("Kunde inte återställa lösenordet");
  }

  return response.json();
}