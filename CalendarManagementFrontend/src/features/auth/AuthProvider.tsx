import { useEffect, useState, type ReactNode } from "react";
import * as authApi from "./api/authApi";
import { AuthContext } from "./authContext";
import { ADMIN_ROLE, type CurrentUser } from "./types/auth";

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // När appen startar (eller sidan laddas om): är cookien fortfarande giltig?
  useEffect(() => {
    let ignore = false;

    authApi
      .getCurrentUser()
      .then((currentUser) => {
        if (!ignore) setUser(currentUser);
      })
      .catch(() => {
        if (!ignore) setUser(null);
      })
      .finally(() => {
        if (!ignore) setIsLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, []);

  async function login(email: string, password: string) {
    const loggedInUser = await authApi.login(email, password);
    setUser(loggedInUser);
  }

  async function logout() {
    await authApi.logout();
    setUser(null);
  }

  const value = {
    user,
    isLoading,
    isAdmin: user?.roles.includes(ADMIN_ROLE) ?? false,
    isCustomer: user?.roles.includes("Customer") ?? false,
    login,
    logout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}