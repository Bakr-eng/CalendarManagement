import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import ActivityAttachments from "../features/activities/components/ActivityAttachments";
import ActivityDetailsLayout from "../features/activities/components/ActivityDetailsLayout";
import "../features/activities/components/ActivityOverview.css";
import { useAuth } from "../features/auth/authContext";
import {
  type Section,
} from "../features/activities/activitySections";
import CustomerSubmissions from "../features/activities/components/CustomerSubmissions";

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

function ActivityDetailsPage() {
  const { id } = useParams();
  const [activity, setActivity] = useState<Activity | null>(null);
  const [activeSection, setActiveSection] = useState<Section>("overview");
  const { isCustomer } = useAuth();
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
  useEffect(() => {
  if (isCustomer) {
    setActiveSection("customer-submissions");
  }
}, [isCustomer]);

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
      <div style={{ padding: "20px", color: "var(--uv-text)" }}>
        <p>Laddar aktivitet...</p>
      </div>
    );
  }

  return (
    <ActivityDetailsLayout
      activeSection={activeSection}
      onSectionChange={setActiveSection}
    >
      {activeSection === "overview" && (
        <div className="activity-overview">


      <div className="activity-summary-card">
        <div className="activity-summary-header">
          <h2>Aktivitet #{activity.id}</h2>

          <button
            type="button"
            className="activity-summary-pdf"
            onClick={handleExportPdf}
          >
            Exportera PDF
          </button>
        </div>


            <div className="activity-summary-details">
              <p>
                <strong>Typ:</strong> {activity.type}
              </p>
              <p>
                <strong>Datum:</strong> {new Date(activity.date).toLocaleDateString("sv-SE")}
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
        </div>
      )}
      {/* --------------- Bilagor i sidomenyn ---------------- */}
      {activeSection === "attachments" && <ActivityAttachments />}
      {/* --------------- Kundinskickningar i sidomenyn ---------------- */}
      {activeSection === "customer-submissions" && <CustomerSubmissions />}
    </ActivityDetailsLayout>
  );
}

export default ActivityDetailsPage;