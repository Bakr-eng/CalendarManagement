import { useEffect, useState } from "react";
import "./ActivityOverviewSections.css";

type SectionId =
  | "schedule"
  | "hotel"
  | "travel"
  | "technical"
  | "contact"
  | "venue";

type InformationField = {
  fieldKey: string;
  label: string;
  value: string;
  manuallyCompleted: boolean;
  isComplete: boolean;
};

type SectionResult = {
  id: SectionId;
  title: string;
  completed: number;
  total: number;
  missing: string[];
  error: boolean;
};

type Props = {
  activityId: number;
  onOpenSection: (section: SectionId) => void;
};

const sections: {
  id: SectionId;
  name: string;
}[] = [
  { id: "schedule", name: "Dagschema" },
  { id: "hotel", name: "Hotell" },
  { id: "travel", name: "Resa" },
  { id: "technical", name: "Teknik" },
  { id: "contact", name: "Kontakt" },
  { id: "venue", name: "Plats" }
];

function getStatus(completed: number, total: number) {
  if (total === 0 || completed === 0) {
    return { text: "Ej påbörjad", color: "#dc3545" };
  }

  if (completed === total) {
    return { text: "Klar", color: "#28a745" };
  }

  return { text: "Pågående", color: "#ffc107" };
}

export default function ActivityOverviewSections({
  activityId,
  onOpenSection
}: Props) {
  const [results, setResults] = useState<{
    activityId: number;
    sections: SectionResult[];
  } | null>(null);

  useEffect(() => {
    if (!Number.isInteger(activityId) || activityId <= 0) {
      return;
    }

    const controller = new AbortController();

    async function loadSections() {
      const loaded = await Promise.all(
        sections.map(async section => {
          try {
            const response = await fetch(
              `/api/activities/${activityId}/information-fields/${encodeURIComponent(section.name)}`,
              { signal: controller.signal }
            );

            if (!response.ok) {
              throw new Error("Kunde inte hämta fält.");
            }

            const fields: InformationField[] =
              await response.json();

            return {
              id: section.id,
              title: section.name,
              completed: fields.filter(f => f.isComplete).length,
              total: fields.length,
              missing: fields
                .filter(f => !f.isComplete)
                .map(f => f.label),
              error: false
            };
          } catch {
            return {
              id: section.id,
              title: section.name,
              completed: 0,
              total: 0,
              missing: [],
              error: true
            };
          }
        })
      );

      if (!controller.signal.aborted) {
        setResults({
          activityId,
          sections: loaded
        });
      }
    }

    void loadSections();

    return () => controller.abort();
  }, [activityId]);

  const currentResults =
    results?.activityId === activityId
      ? results.sections
      : null;

  return (
    <section className="overview-sections">
      <div className="overview-sections-heading">
        <div>
          <h2>Informationsstatus</h2>
          <p>Se vad som är klart och vad som behöver fyllas i.</p>
        </div>
      </div>

      {!currentResults ? (
        <p>Laddar sektionsstatus...</p>
      ) : (
        <div className="overview-sections-grid">
          {currentResults.map(section => {
            const status = getStatus(
              section.completed,
              section.total
            );

            return (
              <button
                type="button"
                key={section.id}
                className="overview-section-card"
                onClick={() => onOpenSection(section.id)}
              >
                <div className="overview-section-top">
                  <strong>{section.title}</strong>

                  <span
                    className="overview-status-dot"
                    style={{
                      backgroundColor: section.error
                        ? "#888"
                        : status.color
                    }}
                  />
                </div>

                {section.error ? (
                  <p>Kunde inte hämta informationen.</p>
                ) : (
                  <>
                    <span
                      className="overview-section-status"
                      style={{ color: status.color }}
                    >
                      {status.text} · {section.completed}/{section.total} fält
                    </span>

                    <p className="overview-section-missing">
                      {section.total === 0
                        ? "Inga informationsfält definierade."
                        : section.missing.length > 0
                          ? `Saknas: ${section.missing.join(", ")}`
                          : "Alla informationsfält är klara."}
                    </p>
                  </>
                )}

                <span className="overview-section-link">
                  Öppna sektion →
                </span>
              </button>
            );
          })}
        </div>
      )}
    </section>
  );
}
