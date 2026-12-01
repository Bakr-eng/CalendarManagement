
export interface User {
  id: number;
  name: string;
}

export async function getUsers(): Promise<User[]> {
    const response = await fetch("/api/persons");

  if (!response.ok) {
    throw new Error("Failed to fetch users");
  }

  return response.json();
}
