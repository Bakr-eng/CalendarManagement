import type { CurrentUser } from "../types/auth";

const BASE_URL = "/api/auth";

export async function login(email: string, password: string): Promise<CurrentUser> {
  const response = await fetch(`${BASE_URL}/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password }),
  });

  if (!response.ok) {
    // Backend skickar t.ex. { "detail": "Fel e-post eller lösenord." }
    let message = "Kunde inte logga in.";
    try {
      const problem: { detail?: string } = await response.json();
      if (problem.detail) message = problem.detail;
    } catch {
      // svaret var inte JSON – använd standardtexten
    }
    throw new Error(message);
  }

  return response.json();
}

// Loggar ut. Backend tar bort cookien.
export async function logout(): Promise<void> {
  await fetch(`${BASE_URL}/logout`, { method: "POST" });
}

// Vem är inloggad? null = ingen (backend svarade 401).
// React kan inte läsa cookien själv (HttpOnly), så vi frågar backend.
export async function getCurrentUser(): Promise<CurrentUser | null> {
  const response = await fetch(`${BASE_URL}/me`);

  if (response.status === 401) {
    return null;
  }

  if (!response.ok) {
    throw new Error("Kunde inte kontrollera inloggningen.");
  }

  return response.json();
}