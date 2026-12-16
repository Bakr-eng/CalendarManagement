import { useEffect, useState } from "react";
import "./OtherInformation.css";

type Props = {
  activityId: number;
};

type InformationField = {
  fieldKey: string;
  value: string;
};

export default function OtherInformation({ activityId }: Props) {
  const [text, setText] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [dirty, setDirty] = useState(false);
  const [error, setError] = useState("");
  const [saved, setSaved] = useState(false);
  const [savedText, setSavedText] = useState("");
  // Det kunden har skrivit via kundlänken (bara läsa här)
  const [customerNotes, setCustomerNotes] = useState("");

  const url = `/api/activities/${activityId}/information-fields/${encodeURIComponent("Övrigt")}`;

  useEffect(() => {
    const controller = new AbortController();

    async function loadNotes() {
      setLoading(true);
      setError("");

      try {
        const response = await fetch(url, {
          signal: controller.signal,
        });

        if (!response.ok) {
          throw new Error("Kunde inte hämta informationen.");
        }

        const fields: InformationField[] = await response.json();

        if (!controller.signal.aborted) {
  const value =
    fields.find(f => f.fieldKey === "extraNotes")?.value ?? "";

  setText(value);
  setSavedText(value);

  setCustomerNotes(
    fields.find(f => f.fieldKey === "customerNotes")?.value ?? ""
  );
}
      } catch {
        if (!controller.signal.aborted) {
          setError("Kunde inte hämta informationen.");
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    void loadNotes();

    return () => controller.abort();
  }, [url]);

  async function saveNotes() {
    setSaving(true);
    setError("");
    setSaved(false);

    try {
      const response = await fetch(`${url}/extraNotes`, {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          value: text,
          manuallyCompleted: false,
        }),
      });

      if (!response.ok) {
        throw new Error("Kunde inte spara informationen.");
      }

      const result: InformationField = await response.json();
      setText(result.value);
      setSavedText(result.value);
      setDirty(false);
      setSaved(true);
    } catch {
      setError("Kunde inte spara informationen.");
    } finally {
      setSaving(false);
    }
  }

 
return (
  <section className="other-information">
    <div className="other-information-header">
      <h2>Övrigt</h2>
      <p>
        Lägg till anteckningar eller annan information
        som kan vara bra att känna till.
      </p>
    </div>

    {loading ? (
      <p>Laddar information...</p>
    ) : (
      <>
        {/* Kundens anteckningar – skrivs av kunden via kundlänken */}
        <div className="other-information-customer">
          <h3>Kundens anteckningar</h3>
          {customerNotes ? (
            <p className="other-information-customer-text">{customerNotes}</p>
          ) : (
            <p className="other-information-customer-empty">
              Kunden har inte skrivit något ännu.
            </p>
          )}
        </div>

      {savedText ? (
  <div className="saved-information">
    <h3>Sparad information</h3>
    <p>{savedText}</p>
  </div>
) : (
  <div className="saved-information-empty">
    Ingen information sparad än
  </div>
)}
        <div className="other-information-field">
          <label htmlFor="extra-notes">Anteckningar</label>

          <textarea
            id="extra-notes"
            value={text}
            rows={12}
            maxLength={50000}
            disabled={saving}
            placeholder="Skriv extra information här..."
            onChange={(e) => {
              setText(e.target.value);
              setDirty(true);
              setSaved(false);
            }}
          />
        </div>

        <div className="other-information-actions">
          {saved && (
            <span className="other-information-success" role="status">
              Ändringarna har sparats
            </span>
          )}

          <button
            type="button"
            className="activity-save-button"
            onClick={() => void saveNotes()}
            disabled={saving || !dirty}
          >
            {saving ? "Sparar..." : "Spara ändringar"}
          </button>
        </div>
      </>
    )}

    {error && (
      <p role="alert" className="other-information-error">
        {error}
      </p>
    )}
  </section>
);
}