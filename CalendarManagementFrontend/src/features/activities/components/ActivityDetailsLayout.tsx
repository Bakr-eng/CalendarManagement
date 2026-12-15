import { Link } from "react-router-dom";
import type { ReactNode } from "react";
import { sections, type Section,} from "../activitySections";
import "./ActivityDetailsLayout.css";
import SectionInformationFields from "./SectionInformationFields";
import { getChecklistStatus } from "../services/checklistStatus";
import { useParams } from "react-router-dom";
import { useEffect, useState } from "react";
import ActivityOverviewSections from "./ActivityOverviewSections";
import ActivityAttachments from "./ActivityAttachments";
import { useAuth } from "../../auth/authContext";


type Props = {
  children: ReactNode;
  activeSection: Section;
  onSectionChange: (section: Section) => void;
  refreshNotifications: number;
};

function getStatusIcon(status?: string) {
  switch (status) {
    case "Complete":
      return "🟢";
    case "InProgress":
      return "🟠";
    default:
      return "🔴";
  }
}

const informationSections: Record<
  string,
  { section: string; title: string }
> = {
  schedule: { section: "Dagschema", title: "Dagschema" },
  hotel: { section: "Hotell", title: "Hotell" },
  travel: { section: "Resa", title: "Resa" },
  technical: { section: "Teknik", title: "Teknik" },
  contact: { section: "Kontakt", title: "Kontakt" },
  venue: { section: "Plats", title: "Plats" }
};

export default function ActivityDetailsLayout({
  children,
  activeSection,
  onSectionChange,
  refreshNotifications,
}: Props) {


async function fetchInformationStatus(
  activityId: number,
  sectionId: string,
  signal?: AbortSignal
): Promise<string> {
  const section = informationSections[sectionId].section;

  const response = await fetch(
    `/api/activities/${activityId}/information-fields/${encodeURIComponent(section)}`,
    { signal }
  );

  if (!response.ok) {
    throw new Error(`Kunde inte hämta status för ${section}.`);
  }

  const fields: { isComplete: boolean }[] =
    await response.json();

  const completed = fields.filter(
    field => field.isComplete
  ).length;

  return getChecklistStatus(
    fields.length,
    completed
  ).status;
}

  const selectedInformation = informationSections[activeSection];


const { id } = useParams();
const activityId = Number(id);
const { isCustomer } = useAuth();
const [informationStatuses, setInformationStatuses] =
  useState<Record<string, string>>({});
  const [pendingSubmissionCount, setPendingSubmissionCount] =
  useState(0);

useEffect(() => {
  if (!Number.isInteger(activityId) || activityId <= 0) {
    return;
  }

  const controller = new AbortController();

  async function loadStatuses() {
    const results = await Promise.all(
      Object.keys(informationSections).map(async sectionId => {
        try {
          const status = await fetchInformationStatus(
            activityId,
            sectionId,
            controller.signal
          );

          return { sectionId, status };
        } catch {
          return null;
        }
      })
    );

    if (controller.signal.aborted) return;

    const statuses: Record<string, string> = {};

    for (const result of results) {
      if (result) {
        statuses[result.sectionId] = result.status;
      }
    }

    setInformationStatuses(statuses);
  }

  void loadStatuses();

  return () => controller.abort();
}, [activityId]);
useEffect(() => {
  if (!Number.isInteger(activityId) || activityId <= 0) {
    return;
  }

  async function loadPendingSubmissions() {
    try {
      const response = await fetch(
        `/api/customer-submissions/${activityId}`
      );

      if (!response.ok) {
        return;
      }

      const submissions = await response.json();

      const pending = submissions.filter(
        (submission: { status: string }) =>
          submission.status === "Pending"
      ).length;

      setPendingSubmissionCount(pending);
    } catch {
      setPendingSubmissionCount(0);
    }
  }

  void loadPendingSubmissions();
}, [activityId, refreshNotifications]);

  return (
    <>
      <header className="activity-topbar">
        <Link to="/calendar" className="activity-back">
          ← Tillbaka till kalendern
        </Link>
      </header>

      <div className="activity-layout">
        <aside className="activity-sidebar">
          <h2>Aktivitet</h2>

          <nav aria-label="Aktivitetsmeny">
            {sections
  .filter(
    (section) =>
      !isCustomer ||
      section.id === "customer-submissions"
  )
  .map((section) => (
              <button
                key={section.id}
                type="button"
                className={
                  activeSection === section.id ? "activity-nav-item active" : "activity-nav-item"
                }
                aria-current={activeSection === section.id ? "page" : undefined}
                onClick={() => onSectionChange(section.id)}
              >
                {/* Bara sektioner med checklista har en statusprick */}
               {informationSections[section.id] && getStatusIcon(informationStatuses[section.id])}
                {section.id === "customer-submissions"
  ? isCustomer
    ? "Information till arrangören"
    : `${pendingSubmissionCount > 0 ? "🔔 " : ""}Kundinformation`
  : section.label}
              </button>
            ))}
          </nav>
        </aside>

        
      <main className="activity-main">
      {selectedInformation ? (
        <SectionInformationFields
          key={activeSection}
          section={selectedInformation.section}
          title={selectedInformation.title}
          onSaved={(status) => {
            setInformationStatuses((previous) => ({
              ...previous,
              [activeSection]: status,
            }));
          }}
        />
        ) : activeSection === "overview" ? (
          <>
            {children}

            <ActivityOverviewSections
              activityId={activityId}
              onOpenSection={onSectionChange}
            />

            <ActivityAttachments />
          </>
        ) : (
          children
        )}
      </main>
      </div>
    </>
  );
}