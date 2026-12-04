// Samma värden som Roles.cs i backend
export type StaffRole = "Admin" | "Employee";

export const roleLabels: Record<StaffRole, string> = {
  Admin: "Admin",
  Employee: "Medarbetare",
};

// Samma form som PersonDto i backend
export interface Person {
  id: number;
  name: string;
  isStaff: boolean;        
  email: string | null;    // bara personal
  role: StaffRole | null;  // bara personal
}

export interface CreatePersonRequest {
  name: string;
  isStaff: boolean;
  email?: string;
  role?: StaffRole;
  password?: string;
}

export interface ResetPasswordResult {
  temporaryPassword: string;
}