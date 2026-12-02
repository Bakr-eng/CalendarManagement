import { Navigate, Outlet, useLocation } from "react-router-dom";
import { useAuth } from "../authContext";

// Sidan man försökte nå sparas i "from", så man kommer tillbaka dit efter inloggningen.
export function RequireAuth() {
  const { user, isLoading } = useAuth();
  const location = useLocation();

  // Vänta tills vi vet svaret från /api/auth/me
  if (isLoading) {
    return <p style={{ padding: 20 }}>Laddar...</p>;
  }

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />;
  }

  // Inloggad – visa sidan
  return <Outlet />;
}