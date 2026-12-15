// Anrop som kunden gör via länken – ingen inloggning.
// Backend svarar 404 om länken inte finns, har gått ut eller har stängts.

export interface PublicActivity {
  date: string;
  type: string;
  locationName: string | null;
  locationCity: string | null;
  customerNotes: string;
  expiresAtUtc: string;
}

export interface UploadedImage {
  id: number;
  fileName: string;
}

// Kastas när länken inte gäller – sidan visar då ett eget meddelande
export class InvalidLinkError extends Error {
  constructor() {
    super("Länken är inte längre giltig.");
  }
}

function baseUrl(token: string) {
  return `/api/public/customer-link/${encodeURIComponent(token)}`;
}

// Läser felmeddelandet från en 400 (t.ex. "Bilden får vara högst 10 MB.")
async function readErrorMessage(response: Response, fallback: string): Promise<string> {
  if (response.status === 404) {
    throw new InvalidLinkError();
  }

  if (response.status !== 400) {
    return fallback;
  }

  try {
    const problem: { errors?: Record<string, string[]> } = await response.json();
    const messages = Object.values(problem.errors ?? {}).flat();
    return messages.length > 0 ? messages.join(" ") : fallback;
  } catch {
    return fallback;
  }
}

export async function getPublicActivity(token: string): Promise<PublicActivity> {
  const response = await fetch(baseUrl(token));

  if (!response.ok) {
    throw new Error(await readErrorMessage(response, "Kunde inte hämta informationen."));
  }

  return response.json();
}

export async function saveCustomerNotes(token: string, value: string): Promise<void> {
  const response = await fetch(`${baseUrl(token)}/notes`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ value }),
  });

  if (!response.ok) {
    throw new Error(await readErrorMessage(response, "Kunde inte spara anteckningarna."));
  }
}

export async function uploadCustomerImage(token: string, file: File): Promise<UploadedImage> {
  const formData = new FormData();
  formData.append("file", file);

  // Ingen Content-Type här – webbläsaren sätter den själv för FormData
  const response = await fetch(`${baseUrl(token)}/images`, {
    method: "POST",
    body: formData,
  });

  if (!response.ok) {
    throw new Error(await readErrorMessage(response, `Kunde inte ladda upp ${file.name}.`));
  }

  return response.json();
}