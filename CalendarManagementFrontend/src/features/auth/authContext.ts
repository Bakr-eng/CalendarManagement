import { createContext, useContext } from "react";
import type { CurrentUser } from "./types/auth";

// Det som alla komponenter kan få veta om inloggningen
export interface AuthContextValue {
  user: CurrentUser | null;
  isLoading: boolean;
  isAdmin: boolean;
  isCustomer: boolean;
  login: (email: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

// Används i komponenter: const { user, isAdmin, isCustomer, logout } = useAuth();
export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth måste användas inuti <AuthProvider>.");
  }
  return context;
}