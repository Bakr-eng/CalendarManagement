import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import ActivityAttachments from "../features/activities/components/ActivityAttachments";
import ActivityDetailsLayout from "../features/activities/components/ActivityDetailsLayout";
import "../features/activities/components/ActivityOverview.css";
import { useAuth } from "../features/auth/authContext";
import { getActivityTypeLabel } from "../features/activities/activityTypeLabels";
import {
  type Section,
} from "../features/activities/activitySections";
import CustomerSubmissions from "../features/activities/components/CustomerSubmissions";
import type { Activity } from "../features/activities/services/activityService";
import CreateActivityForm from "../features/activities/components/CreateActivityForm";
import { deleteActivity } from "../features/activities/services/activityService";
import OtherInformation from "../features/activities/components/OtherInformation";
import CustomerLinkSection from "../features/activities/components/CustomerLinkSection";


function ActivityDetailsPage() {
  const { id } = useParams();
  const [activity, setActivity] = useState<Activity | null>(null);
  const [activeSection, setActiveSection] = useState<Section>("overview");
  const [refreshNotifications, setRefreshNotifications] = useState(0);
  const [isEditing, setIsEditing] = useState(false);
  const navigate = useNavigate();
  const [isDeleting, setIsDeleting] = useState(false);
  const [deleteError, setDeleteError] = useState("");
  const { isAdmin } = useAuth();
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
  
async function handleActivityUpdated() {
  try {
    const response = await fetch(`/api/activities/${id}`);

    if (!response.ok) {
      throw new Error("Kunde inte hämta aktiviteten.");
    }

    const updatedActivity: Activity = await response.json();

    setActivity(updatedActivity);
    setIsEditing(false);
  } catch (error) {
    console.error(error);
  }
}

async function handleDeleteActivity() {
  if (!activity || isDeleting) return;

  const confirmed = window.confirm(
    `Vill du verkligen ta bort aktivitet #${activity.id}?\n\n` +
    "Bilagor och informationsfält kommer också att tas bort. " +
    "Detta kan inte ångras."
  );

  if (!confirmed) return;

  setIsDeleting(true);
  setDeleteError("");

  try {
    await deleteActivity(activity.id);
    navigate("/calendar", { replace: true });
  } catch (error) {
    console.error(error);
    setDeleteError("Kunde inte ta bort aktiviteten.");
  } finally {
    setIsDeleting(false);
  }
}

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
    <>
    <ActivityDetailsLayout
  activeSection={activeSection}
  onSectionChange={setActiveSection}
  refreshNotifications={refreshNotifications}
>
      {activeSection === "overview" && (
        <div className="activity-overview">


      <div className="activity-summary-card">
        <div className="activity-summary-header">
        <h2>Aktivitet #{activity.id}</h2>

        <div className="activity-summary-actions">
          {isAdmin && (
  <button
    type="button"
    className="activity-summary-edit"
    onClick={() => setIsEditing(true)}
  >
    Redigera
  </button>
)}

          <button
            type="button"
            className="activity-summary-pdf"
            onClick={handleExportPdf}
          >
            Exportera PDF
          </button>

          {isAdmin && (
            <button
              type="button"
              className="activity-summary-delete"
              onClick={handleDeleteActivity}
              disabled={isDeleting}
            >
              {isDeleting ? "Tar bort..." : "Ta bort"}
            </button>
          )}
        </div>
          {deleteError && (
    <p role="alert" className="activity-delete-error">
      {deleteError}
    </p>
  )}
      </div>


            <div className="activity-summary-details">
              <p>
                <strong>Typ:</strong> {getActivityTypeLabel(activity.type)}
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
          {/* Kundlänk – bara för Admin */}                         
          {isAdmin && <CustomerLinkSection activityId={activity.id} />} 
        </div>
      )}
      {/* --------------- Bilagor i sidomenyn ---------------- */}
      {activeSection === "attachments" && <ActivityAttachments />}

      {/* --------------- Övrig information i sidomenyn ---------------- */}
      {activeSection === "other" && <OtherInformation activityId={activity.id} />}

      {/* --------------- Kundinskickningar i sidomenyn ---------------- */}
      {activeSection === "customer-submissions" && (
  <CustomerSubmissions
    onSubmissionUpdated={() =>
      setRefreshNotifications(previous => previous + 1)
    }
  />
)}

    </ActivityDetailsLayout>

    {isEditing && (
      <div className="activity-edit-overlay">
        <div
          className="activity-edit-dialog"
          role="dialog"
          aria-modal="true"
          aria-label="Redigera aktivitet"
        >
          <CreateActivityForm
            initialActivity={activity}
            onCreated={handleActivityUpdated}
            onCancel={() => setIsEditing(false)}
          />
        </div>
      </div>
    )}
  </>
);
}

export default ActivityDetailsPage;

