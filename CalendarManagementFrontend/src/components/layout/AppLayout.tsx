import { useState } from "react";
import { NavLink, Outlet, useNavigate } from "react-router-dom";
import { useAuth } from "../../features/auth/authContext";
import { MOBILE_QUERY, useMediaQuery } from "../../useMediaQuery";
import "./AppLayout.css";

interface NavItem {
  to: string;
  label: string;
  icon: string;
  adminOnly?: boolean; // visas bara för Admin
}

const navItems: NavItem[] = [
  { to: "/", label: "Hem", icon: "🏠" },
  { to: "/calendar", label: "Kalender", icon: "📅" },
  { to: "/customers", label: "Kunder", icon: "👥" },
  { to: "/locations", label: "Platser", icon: "📍" },
  { to: "/persons", label: "Personer", icon: "🧑‍💼", adminOnly: true },
];

function AppLayout() {
  const [isOpen, setIsOpen] = useState(false);
  const isMobile = useMediaQuery(MOBILE_QUERY);
  const { user, isAdmin, isCustomer, logout } = useAuth();
  const navigate = useNavigate();

  async function handleLogout() {
    await logout();
    navigate("/login", { replace: true });
  }

  return (
    <div className="layout">
      <aside className={isOpen ? "sidebar sidebar-open" : "sidebar"}>
        <button
          type="button"
          className="sidebar-toggle"
          onClick={() => setIsOpen((prev) => !prev)}
          aria-label={isOpen ? "Stäng meny" : "Öppna meny"}
          aria-expanded={isOpen}
          aria-controls="sidebar-nav"
        >
          ☰
        </button>

        {/* Länkarna finns bara när menyn är öppen */}
        {isOpen && (
          <nav id="sidebar-nav" className="sidebar-nav" aria-label="Huvudmeny">
            {navItems
              .filter((item) => {
  if (isCustomer) {
    return item.to === "/" || item.to === "/calendar";
  }

  return !item.adminOnly || isAdmin;
})
              .map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === "/"}
                // I mobilen ligger menyn över sidan – stäng den när man har valt
                onClick={() => {
                  if (isMobile) setIsOpen(false);
                }}
                className={({ isActive }) =>
                  isActive ? "sidebar-link sidebar-link-active" : "sidebar-link"
                }
              >
                <span className="sidebar-icon" aria-hidden="true">
                  {item.icon}
                </span>
                <span className="sidebar-label">{item.label}</span>
              </NavLink>
            ))}

            {/* Vem är inloggad + logga ut */}
            <div className="sidebar-user">
              <span className="sidebar-user-name">{user?.fullName}</span>
              <button type="button" className="sidebar-link sidebar-logout" onClick={handleLogout}>
                <span className="sidebar-icon" aria-hidden="true">
                  🚪
                </span>
                <span className="sidebar-label">Logga ut</span>
              </button>
            </div>
          </nav>
        )}
      </aside>

      <main className="layout-content">
        <Outlet />
      </main>
    </div>
  );
}

export default AppLayout;