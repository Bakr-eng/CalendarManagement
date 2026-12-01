import { useSyncExternalStore } from "react";

// Returnerar true när skärmen matchar media query.
// Uppdateras automatiskt när fönstret ändrar storlek eller mobilen vänds.
export function useMediaQuery(query: string): boolean {
  return useSyncExternalStore(
    // 1. Hur React ska lyssna på ändringar
    (onChange) => {
      const mediaQuery = window.matchMedia(query);
      mediaQuery.addEventListener("change", onChange);
      return () => mediaQuery.removeEventListener("change", onChange);
    },
    // 2. Hur React läser av värdet just nu
    () => window.matchMedia(query).matches,
  );
}

// Samma brytpunkt överallt i appen
export const MOBILE_QUERY = "(max-width: 640px)";