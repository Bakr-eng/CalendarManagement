// Samma form som CurrentUserDto i backend
export interface CurrentUser {
  id: string;
  email: string;
  fullName: string;
  roles: string[];
}

// Samma namn som Roles.cs i backend
export const ADMIN_ROLE = "Admin";