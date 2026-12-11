import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../features/auth/authContext";
import { getActivities, type Activity } from "../features/activities/services/activityService";
import "./HomePage.css";
import { getActivityTypeLabel } from "../features/activities/activityTypeLabels";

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
  // true = listan visar bara aktiviteter som saknar ansvarig
  const [showMissingOnly, setShowMissingOnly] = useState(false);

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

  const byDate = (a: Activity, b: Activity) => activityDateKey(a).localeCompare(activityDateKey(b));

  const upcoming = activities
    .filter((a) => activityDateKey(a) >= today && activityDateKey(a) <= inSevenDays)
    .sort(byDate);

  const todayCount = activities.filter((a) => activityDateKey(a) === today).length;
  const weekCount = activities.filter(
    (a) => activityDateKey(a) >= weekStart && activityDateKey(a) <= weekEnd,
  ).length;

  // Alla kommande aktiviteter utan ansvarig (inte bara 7 dagar framåt).
  // Gamla räknas inte – de är redan över.
  const missingResponsible = activities
    .filter((a) => activityDateKey(a) >= today && !a.responsiblePersonName)
    .sort(byDate);

  // Det som visas i listan: kommande 7 dagar, eller bara de som saknar ansvarig
  const listedActivities = showMissingOnly ? missingResponsible : upcoming;

  // "Bakr Ahmed" -> "Bakr"
  const firstName = user?.fullName.split(" ")[0] ?? "";

  return (
    <div className="home">
      {/* Namn till vänster, datum till höger */}
      <header className="home-header">
        <h1>
          {greeting()}, {firstName} 👋
        </h1>
        <p className="home-date">
          {now.toLocaleDateString("sv-SE", { weekday: "long", day: "numeric", month: "long" })}
        </p>
      </header>

      {isLoading && <p>Laddar...</p>}
      {error && <p role="alert">{error}</p>}

      {!isLoading && !error && (
        <>
          {/* ---------- Siffror: "Idag: 2" ---------- */}
          <div className="home-summary">
            <span className="home-summary-item">
              Idag: <strong>{todayCount}</strong>
            </span>
            <span className="home-summary-item">
              Denna vecka: <strong>{weekCount}</strong>
            </span>

            {/* Knapp som växlar listan. Visas bara när något saknar ansvarig. */}
            {missingResponsible.length > 0 && (
              <button
                type="button"
                className={
                  showMissingOnly
                    ? "home-summary-item home-missing home-missing-active"
                    : "home-summary-item home-missing"
                }
                aria-pressed={showMissingOnly}
                onClick={() => setShowMissingOnly((prev) => !prev)}
              >
                ⚠ Saknar ansvarig: <strong>{missingResponsible.length}</strong>
              </button>
            )}
          </div>

          {/* ---------- Listan ---------- */}
          <section className="home-section">
            <h2>{showMissingOnly ? "⚠ Saknar ansvarig" : "📅 Kommande 7 dagar"}</h2>

            {listedActivities.length === 0 ? (
              <p className="home-empty">
                Inga aktiviteter de närmaste 7 dagarna. <Link to="/calendar">Öppna kalendern</Link>
              </p>
            ) : (
              <ul className="home-list">
                {listedActivities.map((activity) => (
                  <li key={activity.id}>
                    <Link to={`/activities/${activity.id}`} className="home-item">
                      <span className="home-item-date">{formatDay(activityDateKey(activity))}</span>
                      <span className="home-item-main">
                        <strong>{getActivityTypeLabel(activity.type)}</strong>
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