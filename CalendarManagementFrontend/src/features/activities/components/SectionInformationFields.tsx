import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getChecklistStatus } from "../services/checklistStatus";
import "./SectionInformationFields.css";
import { useAuth } from "../../auth/authContext";
import SavedInformationSuggestions, {
  type SavedInformationSuggestion
} from "./SavedInformationSuggestions";

type InformationField = {
  fieldKey: string;
  label: string;
  value: string;
  manuallyCompleted: boolean;
  isComplete: boolean;
};

type FieldDraft = {
  value: string;
  manuallyCompleted: boolean;
};

type Props = {
  section: string;
  title: string;
  onSaved?: (status: string) => void;
};

const reusableNameFields: Record<string, string> = {
  Hotell: "hotelName",
  Kontakt: "contactName",
  Plats: "venueName"
};

export default function SectionInformationFields({ section, title, onSaved }: Props) {
  const { id } = useParams();
  const activityId = Number(id);
  const { isCustomer } = useAuth();
  const [fields, setFields] = useState<InformationField[]>([]);
  const [drafts, setDrafts] = useState<Record<string, FieldDraft>>({});
  const [loading, setLoading] = useState(true);
  const [savingKey, setSavingKey] = useState<string | null>(null);
  const [error, setError] = useState("");
  const [showSavedSuggestions, setShowSavedSuggestions] = useState(false);
  const nameFieldKey = reusableNameFields[section];

  const baseUrl =
    `/api/activities/${activityId}/information-fields/${encodeURIComponent(section)}`;

  useEffect(() => {
    const controller = new AbortController();

    async function loadFields() {
      try {
        const response = await fetch(baseUrl, {
          signal: controller.signal
        });

        if (!response.ok) {
          throw new Error("Kunde inte hämta hotellinformationen.");
        }

        const data: InformationField[] = await response.json();

        if (!controller.signal.aborted) {
          setFields(data);
        }
      } catch (err) {
        if (!controller.signal.aborted) {
          setError(
            err instanceof Error ? err.message : "Ett fel uppstod."
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    void loadFields();

    return () => controller.abort();
  }, [baseUrl]);

  function updateDraft(
    field: InformationField,
    changes: Partial<FieldDraft>
  ) {
    setDrafts(previous => ({
      ...previous,
      [field.fieldKey]: {
        value: previous[field.fieldKey]?.value ?? field.value,
        manuallyCompleted:
          previous[field.fieldKey]?.manuallyCompleted ??
          field.manuallyCompleted,
        ...changes
      }
    }));
  }

function applySavedInformation(
  item: SavedInformationSuggestion
) {
  setDrafts(previous => {
    const next = { ...previous };

    for (const field of fields) {
      const savedValue = item.fields[field.fieldKey];

      if (!savedValue?.trim()) continue;

      const currentValue =
        previous[field.fieldKey]?.value ?? field.value;

      // Skriv inte över andra redan ifyllda fält.
      if (
        field.fieldKey !== nameFieldKey &&
        currentValue.trim()
      ) {
        continue;
      }

      next[field.fieldKey] = {
        value: savedValue,
        manuallyCompleted:
          previous[field.fieldKey]?.manuallyCompleted ??
          field.manuallyCompleted
      };
    }

    return next;
  });

  setShowSavedSuggestions(false);
}


async function saveAllFields() {
  const changedFields = fields.filter(
    field => drafts[field.fieldKey] !== undefined
  );

  if (changedFields.length === 0) return;

  setSavingKey("all");
  setError("");

  let updatedFields = [...fields];
  const savedKeys: string[] = [];

  try {
    for (const field of changedFields) {
      const draft = drafts[field.fieldKey];

      const response = await fetch(
        `${baseUrl}/${field.fieldKey}`,
        {
          method: "PUT",
          headers: {
            "Content-Type": "application/json"
          },
          body: JSON.stringify(draft)
        }
      );

      if (!response.ok) {
        throw new Error(`Kunde inte spara ${field.label}.`);
      }

      const saved: InformationField = await response.json();

      updatedFields = updatedFields.map(item =>
        item.fieldKey === saved.fieldKey ? saved : item
      );

      savedKeys.push(field.fieldKey);
    }
  } catch (err) {
    setError(
      err instanceof Error
        ? err.message
        : "Kunde inte spara ändringarna."
    );
  } finally {
    if (savedKeys.length > 0) {
      setFields(updatedFields);

      setDrafts(previous => {
        const next = { ...previous };

        for (const key of savedKeys) {
          delete next[key];
        }

        return next;
      });

      const completedCount = updatedFields.filter(
        item => item.isComplete
      ).length;

      const newStatus = getChecklistStatus(
        updatedFields.length,
        completedCount
      ).status;

      onSaved?.(newStatus);
    }

    setSavingKey(null);
  }
}

  const completedCount = fields.filter(f => f.isComplete).length;
  const status = getChecklistStatus(fields.length, completedCount);

  if (loading) {
    return <p>Laddar hotellinformation...</p>;
  }

  return (
    <section className="hotel-fields">
      <div className="hotel-fields-header">
        <div>
          <h1>{title}</h1>
          <p>Fyll i {title.toLowerCase()} inför aktiviteten.</p>
        </div>

        <span
          className="hotel-status"
          style={{ backgroundColor: status.color }}
        >
          {status.text}
        </span>
      </div>

      <p className="hotel-progress">
        {completedCount} av {fields.length} fält klara
      </p>

      {error && <p className="hotel-error">{error}</p>}

      <div
        className={`hotel-fields-grid ${
          title === "Dagschema" ? "hotel-fields-grid--schedule" : ""
        }`}
      >

      {fields.map(field => {
        const draft = drafts[field.fieldKey] ?? {
          value: field.value,
          manuallyCompleted: field.manuallyCompleted
        };

        const isDirty = drafts[field.fieldKey] !== undefined;
        const isSaving = savingKey !== null;

        return (
          <div
            className={`hotel-field-card ${
              field.isComplete ? "complete" : "incomplete"
            }`}
          >
            <div className="hotel-field-title">
              <strong>{field.label}</strong>

              <span>
                {isDirty
                  ? "Ej sparat"
                  : field.isComplete
                    ? "Klar"
                    : "Saknas"}
              </span>
            </div>
            
            {field.label.toLowerCase() === "beskrivning" ? (
              <textarea
                className="hotel-field-input hotel-field-textarea"
                value={draft.value}
                disabled={isSaving || isCustomer}
                rows={4}
                placeholder="Ange beskrivning..."
                onChange={(event) => {
                  updateDraft(field, {
                    value: event.target.value
                  });
                }}
              />
            ) : (
              <input
                className="hotel-field-input"
                type="text"
                value={draft.value}
                disabled={isSaving || isCustomer}
                placeholder={`Ange ${field.label.toLowerCase()}...`}
                onChange={(event) => {
                  updateDraft(field, {
                    value: event.target.value
                  });

                  if (field.fieldKey === nameFieldKey) {
                    setShowSavedSuggestions(true);
                  }
                }}
                onKeyDown={(event) => {
                  if (event.key === "Escape") {
                    setShowSavedSuggestions(false);
                  }
                }}
              />
            )}

              {field.fieldKey === nameFieldKey &&
                showSavedSuggestions && (
                  <SavedInformationSuggestions
                    section={section}
                    query={
                      drafts[field.fieldKey]?.value ?? field.value
                    }
                    onSelect={applySavedInformation}
                  />
                )}

            <div className="hotel-field-bottom">
              <label>
                <input
                  type="checkbox"
                  checked={draft.manuallyCompleted}
                  disabled={isSaving || isCustomer}
                  onChange={event =>
                    updateDraft(field, {
                      manuallyCompleted: event.target.checked
                    })
                  }
                />
                Markera som klar manuellt
              </label>

            </div>
          
        </div>
      );
    })}
  </div>

    {!isCustomer && (
  <div className="hotel-save-actions">
    <button
      type="button"
      className="uv-primary-button activity-save-button"
      onClick={() => void saveAllFields()}
      disabled={
        savingKey !== null ||
        !fields.some(
          field => drafts[field.fieldKey] !== undefined
        )
      }
    >
      {savingKey !== null ? "Sparar..." : "Spara ändringar"}
    </button>
  </div>
)}
  </section>
);

}
