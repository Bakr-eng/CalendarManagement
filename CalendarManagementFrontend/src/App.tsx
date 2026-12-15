import { lazy, Suspense } from "react";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import AppLayout from "./components/layout/AppLayout";
import { AuthProvider } from "./features/auth/AuthProvider";
import { RequireAuth } from "./features/auth/components/RequireAuth";
import HomePage from "./pages/HomePage";
import LoginPage from "./pages/LoginPage";
import ActivityDetailsPage from "./pages/ActivityDetailsPage";

// Laddas först när någon går till sidan
const CalendarPage = lazy(() => import("./pages/CalendarPage"));
const CustomersPage = lazy(() => import("./pages/CustomersPage"));
const LocationsPage = lazy(() => import("./pages/LocationsPage"));
const PersonsPage = lazy(() => import("./pages/PersonsPage"));
const CustomerSubmitPage = lazy(() => import("./pages/CustomerSubmitPage"));

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Suspense fallback={<p>Laddar...</p>}>
          <Routes>
            {/* Öppen sida */}
            <Route path="/login" element={<LoginPage />} />

             {/* Kundens sida via länken – öppen, ingen inloggning */}
            <Route path="/submit/:token" element={<CustomerSubmitPage />} />

            {/* Allt härunder kräver inloggning */}
            <Route element={<RequireAuth />}>
              {/* Vanliga sidor med huvudmenyn */}
              <Route element={<AppLayout />}>
                <Route path="/" element={<HomePage />} />
                <Route path="/calendar" element={<CalendarPage />} />
                <Route path="/customers" element={<CustomersPage />} />
                <Route path="/locations" element={<LocationsPage />} />
                <Route path="/persons" element={<PersonsPage />} />
              </Route>

              {/* Aktivitetssida med egen sidomeny */}
              <Route path="/activities/:id" element={<ActivityDetailsPage />} />
            </Route>
          </Routes>
        </Suspense>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;