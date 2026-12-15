// Kundlänk för en aktivitet. Bara Admin får anropa (backend kontrollerar).

export interface CustomerLink {
  token: string;
  expiresAtUtc: string; // ISO-datum från backend, t.ex. "2026-12-22T09:15:00"
}

function baseUrl(activityId: number) {
  return `/api/activities/${activityId}/customer-link`;
}

// Hela länken som skickas till kunden, t.ex. https://min-app.se/submit/3F9A...
export function buildCustomerLinkUrl(token: string) {
  return `${window.location.origin}/submit/${token}`;
}

// null = ingen giltig länk (204 från backend)
export async function getCustomerLink(activityId: number): Promise<CustomerLink | null> {
  const response = await fetch(baseUrl(activityId));

  if (response.status === 204) {
    return null;
  }

  if (!response.ok) {
    throw new Error("Kunde inte hämta kundlänken.");
  }

  return response.json();
}

// Skapar en ny länk. En gammal länk slutar fungera.
export async function createCustomerLink(activityId: number): Promise<CustomerLink> {
  const response = await fetch(baseUrl(activityId), { method: "POST" });

  if (!response.ok) {
    throw new Error("Kunde inte skapa kundlänken.");
  }

  return response.json();
}

// Stänger länken direkt
export async function deleteCustomerLink(activityId: number): Promise<void> {
  const response = await fetch(baseUrl(activityId), { method: "DELETE" });

  // 404 = det fanns ingen länk – det är också okej
  if (!response.ok && response.status !== 404) {
    throw new Error("Kunde inte stänga kundlänken.");
  }
}