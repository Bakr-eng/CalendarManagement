// Samma värden som Roles.cs i backend
export type StaffRole =
  | "Admin"
  | "Employee"
  | "Customer";

export const roleLabels: Record<StaffRole, string> = {
  Admin: "Admin",
  Employee: "Medarbetare",
  Customer: "Kund",
};

// Samma form som PersonDto i backend
export interface Person {
  id: number;
  name: string;
  isStaff: boolean;        
  email: string | null;    // bara personal
  role: StaffRole | null;  // bara personal
  appUserId: string | null; // bara personal
}

export interface CreatePersonRequest {
  name: string;
  isStaff: boolean;
  email?: string;
  role?: StaffRole;
  password?: string;
}

// Ändra en person. email skickas bara för personal.
export interface UpdatePersonRequest {
  name: string;
  email?: string;
}

export interface ResetPasswordResult {
  temporaryPassword: string;
}