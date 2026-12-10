import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../features/auth/authContext";

import FullCalendar from "@fullcalendar/react";
import dayGridPlugin from "@fullcalendar/react/daygrid";
import listPlugin from "@fullcalendar/react/list";
import interactionPlugin from "@fullcalendar/react/interaction";
import classicThemePlugin from "@fullcalendar/react/themes/classic";
import svLocale from "@fullcalendar/react/locales/sv";

import "@fullcalendar/react/skeleton.css";
import "@fullcalendar/react/themes/classic/theme.css";
import "@fullcalendar/react/themes/classic/palette.css";

import "./CalendarPage.css";
import "./CalendarTheme.css";
import "../styles/page.css";
import CreateActivityForm from "../features/activities/components/CreateActivityForm";
import { ActivitySearch } from "../features/activities/components/ActivitySearch";
import { ActivitySearchResults } from "../features/activities/components/ActivitySearchResults";
import { formatActivityDetails, getActivities,getMyActivities,type Activity,type ActivityFilter,} from "../features/activities/services/activityService";
import { MOBILE_QUERY, useMediaQuery } from "../useMediaQuery";
import { getActivityTypeLabel } from "../features/activities/activityTypeLabels";

// Dagens datum som "YYYY-MM-DD" (svenskt datumformat ser ut så)
function today(): string {
  return new Date().toLocaleDateString("sv-SE");
}

function getActivityColor(type: string): string {
  switch (type.trim().toLowerCase()) {
    case "gig":
      return "#91c744";

    case "rep":
    case "rehearsal":
      return "#a78bfa";

    case "privat":
    case "private":
      return "#f5b84b";

    case "pre-production":
    case "pre prod.":
      return "#55b9e8";

    case "resdag":
    case "travel day":
      return "#e88962";

    case "semester":
    case "vacation":
      return "#e879a8";

    case "eget arbete":
    case "individual work":
      return "#9ca9b5";

    default:
      return "#91c744";
  }
}

function CalendarPage() {
  const navigate = useNavigate();
  const isMobile = useMediaQuery(MOBILE_QUERY);
  const { isCustomer } = useAuth();
  const [activities, setActivities] = useState<Activity[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [filter, setFilter] = useState<ActivityFilter>({});
  const [selectedDate, setSelectedDate] = useState<string | null>(null);
  // Ökas när en aktivitet har skapats, så att listan hämtas igen
  const [reloadKey, setReloadKey] = useState(0);
  const [currentDate, setCurrentDate] = useState(new Date());

  const hasFilter =
    !!filter.search?.trim() || !!filter.customerId || !!filter.locationId || !!filter.responsiblePersonId;

  useEffect(() => {
    let ignore = false;

    // Vänta 300 ms efter senaste tangenttrycket innan vi söker,
    // så att vi inte skickar ett anrop för varje bokstav
    const timer = setTimeout(() => {
  const loadActivities = isCustomer
  ? getMyActivities()
  : getActivities(filter);

  loadActivities
    .then((data) => {
      if (!ignore) {
        setActivities(data);
        setError(null);
      }
    })
    .catch((err: unknown) => {
      if (!ignore) {
        setError(
          err instanceof Error
            ? err.message
            : "Något gick fel"
        );
      }
    });
}, 300);

    return () => {
      ignore = true;
      clearTimeout(timer);
    };
  }, [filter, reloadKey, isCustomer]);

  const events = activities.map((activity) => ({
    id: activity.id.toString(),
    title: getActivityTypeLabel(activity.type),
    date: activity.date,
    color: getActivityColor(activity.type),
    extendedProps: {
      details: formatActivityDetails(activity),
      responsiblePersonName: activity.responsiblePersonName,
    },
  }));

  const coloredEvents = useMemo(
  () =>
    events.map(event => ({
      ...event,
      color: getActivityColor(String(event.title ?? ""))
    })),
  [events]
);

  const handleMonthPdfExport = () => {
  fetch(
    `/api/activities/month/pdf?year=${currentDate.getFullYear()}&month=${currentDate.getMonth() + 1}`
  )
    .then((res) => res.blob())
.then((blob) => {
  const url = window.URL.createObjectURL(blob);

  const link = document.createElement("a");
  link.href = url;
  link.download =
    `month-${currentDate.getFullYear()}-${currentDate.getMonth() + 1}.pdf`;

  document.body.appendChild(link);
  link.click();

  link.remove();
  window.URL.revokeObjectURL(url);
})
.catch((err) => console.error(err));
};

  return (
    <div className="calendar-page">
      <div className="page-header">
        <h1>Kalender</h1>
        {/* I listvyn finns inga dagrutor att klicka på, så knappen behövs i mobilen */}
        <button type="button" className="page-add-button calendar-new-activity-button" onClick={() => setSelectedDate(today())}>
          + Ny aktivitet
        </button>
      </div>

      <ActivitySearch filter={filter} onChange={setFilter} />

      {error && <p role="alert">{error}</p>}

      {hasFilter && (
        <ActivitySearchResults
          activities={activities}
          onSelect={(activity) => navigate(`/activities/${activity.id}`)}
        />
      )}
     {isMobile && (
  <div className="calendar-export-row">
    <button
      type="button"
      className="calendar-export-button"
      onClick={handleMonthPdfExport}
    >
      Exportera månad till PDF
    </button>
  </div>
)}
      <FullCalendar
        // Ny key = kalendern byggs om, så att rätt startvy används
        // när man går mellan mobil och dator
        key={isMobile ? "mobile" : "desktop"}
        plugins={[dayGridPlugin, listPlugin, interactionPlugin, classicThemePlugin]}
        locale={svLocale}
        // Mobil: en lista över veckan. Dator: hela månaden.
        initialView={isMobile ? "listWeek" : "dayGridMonth"}
        displayEventTime={false}
        colorScheme="dark"

        buttons={{
      exportPdf: {
        text: "Exportera månad till PDF",
        className: "calendar-export-button",
        click: () => {
          void handleMonthPdfExport();
        }
      }
    }}
        
        datesSet={(dateInfo) => {
          setCurrentDate(dateInfo.view.currentStart);
        }}
        // Kortare rubrik i mobilen: "30 nov.–6 dec." i stället för "30 november–6 december 2026"
        titleFormat={isMobile ? { month: "short", day: "numeric" } : undefined}
        headerToolbar={
        isMobile
          ? { left: "title", right: "prev,next" }
          : {
              left: "prev,next today",
              center: "title",
              right: "exportPdf dayGridMonth,listWeek"
            }
        }
        // I mobilen hamnar resten av knapparna under kalendern, nära tummen
        footerToolbar={isMobile ? { left: "today", right: "exportPdf listWeek,dayGridMonth" } : false}
        events={coloredEvents}
        fixedWeekCount={false}
        height={
          isMobile
            ? "auto"
            : "clamp(520px, calc(100dvh - 280px), 900px)"
        }
        dayMaxEvents={isMobile ? 1 : 2}
        eventContent={(arg) => {
          const details = arg.event.extendedProps.details as string;
          const person = arg.event.extendedProps.responsiblePersonName as string | null;
          // Månadsrutorna är för smala i mobilen – visa bara typen där
          const showDetails = !isMobile || arg.view.type === "listWeek";

          return (
            <div className="calendar-event">
              <strong>{getActivityTypeLabel(arg.event.title)}</strong>
              {showDetails && details && <span>{details}</span>}
              {showDetails && person && <span className="calendar-event-person">{person}</span>}
            </div>
          );
        }}
        eventClick={(info) => {
          navigate(`/activities/${info.event.id}`);
        }}
        dateClick={(info) => {
          setSelectedDate(info.dateStr);
        }}
      />

      {selectedDate && (
        <div className="calendar-modal-overlay">
          <div className="calendar-modal">
            <CreateActivityForm
              selectedDate={selectedDate}
              onCancel={() => setSelectedDate(null)}
              onCreated={() => {
                setSelectedDate(null);
                setReloadKey((key) => key + 1);
              }}
              
            />
          </div>
        </div>
      )}
    </div>
  );
}

export default CalendarPage;