import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../features/auth/authContext";
import { getActivities, type Activity } from "../features/activities/services/activityService";
import "./HomePage.css";

// ---------- Hjälpfunktioner för datum ----------
// Vi jämför datum som text "YYYY-MM-DD" – enkelt och utan tidszonsproblem.

function toDateKey(date: Date): string {
  return date.toLocaleDateString("sv-SE"); // svenskt format är YYYY-MM-DD
}

function addDays(date: Date, days: number): Date {
  const copy = new Date(date);
  copy.setDate(copy.getDate() + days);
  return copy;
}

// "2026-12-04T00:00:00" -> "2026-12-04"
function activityDateKey(activity: Activity): string {
  return activity.date.slice(0, 10);
}

// "2026-12-04" -> "fre 4 dec."
function formatDay(dateKey: string): string {
  return new Date(`${dateKey}T00:00`).toLocaleDateString("sv-SE", {
    weekday: "short",
    day: "numeric",
    month: "short",
  });
}

function greeting(): string {
  const hour = new Date().getHours();
  if (hour < 10) return "God morgon";
  if (hour < 18) return "Hej";
  return "God kväll";
}

function HomePage() {
  const { user } = useAuth();
  const [activities, setActivities] = useState<Activity[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let ignore = false;

    getActivities()
      .then((data) => {
        if (!ignore) setActivities(data);
      })
      .catch((err: unknown) => {
        if (!ignore) setError(err instanceof Error ? err.message : "Något gick fel");
      })
      .finally(() => {
        if (!ignore) setIsLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, []);

  // ---------- Räkna ut det som visas ----------
  const now = new Date();
  const today = toDateKey(now);
  const inSevenDays = toDateKey(addDays(now, 6)); // idag + 6 dagar = 7 dagar

  // Måndag och söndag den här veckan (getDay: söndag = 0)
  const daysSinceMonday = (now.getDay() + 6) % 7;
  const weekStart = toDateKey(addDays(now, -daysSinceMonday));
  const weekEnd = toDateKey(addDays(now, 6 - daysSinceMonday));

  const upcoming = activities
    .filter((a) => activityDateKey(a) >= today && activityDateKey(a) <= inSevenDays)
    .sort((a, b) => activityDateKey(a).localeCompare(activityDateKey(b)));

  const todayCount = activities.filter((a) => activityDateKey(a) === today).length;
  const weekCount = activities.filter(
    (a) => activityDateKey(a) >= weekStart && activityDateKey(a) <= weekEnd,
  ).length;
  // Bara kommande aktiviteter – gamla utan ansvarig spelar ingen roll längre
  const missingResponsible = activities.filter(
    (a) => activityDateKey(a) >= today && !a.responsiblePersonName,
  ).length;

  const stats = [
    { label: "Idag", icon: "📅", value: todayCount },
    { label: "Denna vecka", icon: "🗓️", value: weekCount },
    {
      label: "Saknar ansvarig",
      icon: "⚠️",
      value: missingResponsible,
      warning: missingResponsible > 0,
    },
  ];

  // "Bakr Ahmed" -> "Bakr"
  const firstName = user?.fullName.split(" ")[0] ?? "";

  return (
    <div className="home">
      <header className="home-header">
        <p className="home-date">
          {now.toLocaleDateString("sv-SE", { weekday: "long", day: "numeric", month: "long" })}
        </p>
        <h1>
          {greeting()}, {firstName} 👋
        </h1>
        <p className="home-subtitle">Här är det som händer de närmaste dagarna.</p>
      </header>

      {isLoading && <p>Laddar...</p>}
      {error && <p role="alert">{error}</p>}

      {!isLoading && !error && (
        <>
          {/* ---------- Siffror ---------- */}
          <div className="home-stats">
            {stats.map((stat) => (
              <div
                key={stat.label}
                className={stat.warning ? "home-stat home-stat-warning" : "home-stat"}
              >
                <span className="home-stat-icon" aria-hidden="true">
                  {stat.icon}
                </span>
                <span className="home-stat-text">
                  <span className="home-stat-value">{stat.value}</span>
                  <span className="home-stat-label">{stat.label}</span>
                </span>
              </div>
            ))}
          </div>

          {/* ---------- Kommande 7 dagar ---------- */}
          <section className="home-section">
            <h2>📅 Kommande 7 dagar</h2>

            {upcoming.length === 0 ? (
              <p className="home-empty">
                Inga aktiviteter de närmaste 7 dagarna. <Link to="/calendar">Öppna kalendern</Link>
              </p>
            ) : (
              <ul className="home-list">
                {upcoming.map((activity) => (
                  <li key={activity.id}>
                    <Link to={`/activities/${activity.id}`} className="home-item">
                      <span className="home-item-date">{formatDay(activityDateKey(activity))}</span>
                      <span className="home-item-main">
                        <strong>{activity.type}</strong>
                        <span className="home-item-place">
                          {activity.locationName
                            ? `${activity.locationName}, ${activity.locationCity}`
                            : "Ingen plats"}
                        </span>
                      </span>
                      <span
                        className={
                          activity.responsiblePersonName
                            ? "home-item-person"
                            : "home-item-person home-item-missing"
                        }
                      >
                        {activity.responsiblePersonName ?? "⚠ Ingen ansvarig"}
                      </span>
                      <span className="home-item-arrow" aria-hidden="true">
                        ›
                      </span>
                    </Link>
                  </li>
                ))}
              </ul>
            )}
          </section>
        </>
      )}
    </div>
  );
}

export default HomePage;