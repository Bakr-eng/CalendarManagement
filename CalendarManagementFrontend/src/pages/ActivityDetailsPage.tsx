import { useCallback, useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import ChecklistSection from "../components/ChecklistSection";
import ActivityAttachments from "../features/activities/components/ActivityAttachments";
import ActivityDetailsLayout from "../features/activities/components/ActivityDetailsLayout";
import {
  sections,
  type Section,
  type SectionStatuses,
} from "../features/activities/activitySections";

type Activity = {
  id: number;
  date: string;
  type: string;

  responsiblePersonId: number | null;
  responsiblePersonName: string | null;

  customerName: string | null;

  locationName: string | null;
  locationCity: string | null;
};

const checklistTitles = sections
  .map((section) => section.checklistTitle)
  .filter((title): title is string => title !== undefined);

function getOverallStatus(sectionStatuses: SectionStatuses) {
  const statuses = Object.values(sectionStatuses)
    .filter((section) => section.itemCount > 0)
    .map((section) => section.status);

  if (statuses.length === 0) {
    return "NotStarted";
  }

  if (statuses.every((status) => status === "Complete")) {
    return "Complete";
  }

  if (statuses.some((status) => status === "InProgress" || status === "Complete")) {
    return "InProgress";
  }

  return "NotStarted";
}

const statusTexts: Record<string, string> = {
  NotStarted: "Ej påbörjad",
  InProgress: "Pågående",
  Complete: "Klar",
};

function ActivityDetailsPage() {
  const { id } = useParams();
  const [activity, setActivity] = useState<Activity | null>(null);
  const [activeSection, setActiveSection] = useState<Section>("overview");
  const [sectionStatuses, setSectionStatuses] = useState<SectionStatuses>({});
  const handleExportPdf = async () => {
  try {
    const response = await fetch(`/api/activities/${id}/pdf`);

    if (!response.ok) {
      throw new Error("Failed to export PDF");
    }

    const blob = await response.blob();

    const url = window.URL.createObjectURL(blob);

    const link = document.createElement("a");
    link.href = url;
    link.download = `activity-${id}.pdf`;

    document.body.appendChild(link);
    link.click();

    link.remove();
    window.URL.revokeObjectURL(url);
  } catch (error) {
    console.error("PDF export failed:", error);
  }
};

  const handleStatusChange = useCallback((section: string, status: string, itemCount: number) => {
    setSectionStatuses((prev) => {
      const current = prev[section];
      if (current?.status === status && current.itemCount === itemCount) {
        return prev;
      }
      return { ...prev, [section]: { status, itemCount } };
    });
  }, []);

  useEffect(() => {
    fetch(`/api/activities/${id}`)
      .then((res) => {
        if (!res.ok) {
          throw new Error("Failed to fetch activity");
        }

        return res.json();
      })
      .then((data) => {
        setActivity(data);
      })
      .catch((error) => {
        console.error(error);
      });
  }, [id]);

  if (!activity) {
    return (
      <div style={{ padding: "20px", color: "yellow" }}>
        <p>Laddar aktivitet...</p>
      </div>
    );
  }

  const activityId = activity.id;
  const overallStatus = getOverallStatus(sectionStatuses);
  const selected = sections.find((section) => section.id === activeSection);

  function renderChecklist(title: string) {
    return (
      <ChecklistSection
        key={title}
        title={title}
        activityId={activityId}
        onStatusChange={handleStatusChange}
      />
    );
  }

  return (
    <ActivityDetailsLayout
      activeSection={activeSection}
      onSectionChange={setActiveSection}
      sectionStatuses={sectionStatuses}
    >
      {activeSection === "overview" && (
        <div className="activity-overview">
          <h1>Aktivitetsdetaljer</h1>

      <div
        style={{
          backgroundColor: "#080000",
          color: "#d8a80a",
          padding: "24px",
          borderRadius: "12px",
          boxShadow: "0 4px 12px rgba(236, 195, 13, 0.1)",
        }}
      >
        <h2>Aktivitet #{activity.id}</h2>

<button
  type="button"
  onClick={handleExportPdf}
>
  Export PDF
</button>

            <div className="activity-info">
              <p>
                <strong>Typ:</strong> {activity.type}
              </p>
              <p>
                <strong>Datum:</strong> {new Date(activity.date).toLocaleDateString("sv-SE")}
              </p>
              <p>
                <strong>Status:</strong> {statusTexts[overallStatus]}
              </p>
              <p>
                <strong>Ansvarig person:</strong>{" "}
                {activity.responsiblePersonName ?? "Ingen tilldelad"}
              </p>
              <p>
                <strong>Kund:</strong> {activity.customerName ?? "Ingen kund"}
              </p>
              <p>
                <strong>Plats:</strong>{" "}
                {activity.locationName
                  ? `${activity.locationName}, ${activity.locationCity}`
                  : "Ingen plats"}
              </p>
            </div>
          </div>

          {/* ---------- Alla checklistor ---------- */}
          <div className="activity-card">
            <h2>Checklista</h2>
            {checklistTitles.map(renderChecklist)}
          </div>

          {/* ---------- Bilagor ---------- */}
          <ActivityAttachments />
        </div>
      )}

      {}
      {selected?.checklistTitle && (
        <div className="activity-card">{renderChecklist(selected.checklistTitle)}</div>
      )}

      {activeSection === "attachments" && <ActivityAttachments />}
    </ActivityDetailsLayout>
  );
}

export default ActivityDetailsPage;