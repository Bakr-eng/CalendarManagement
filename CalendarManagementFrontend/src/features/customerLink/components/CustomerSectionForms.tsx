import { useEffect, useState, type SubmitEvent } from "react";
import {
  getSubmissionForm,
  InvalidLinkError,
  submitSection,
  type SectionDefinition,
  type SentSubmission,
  type SubmissionStatus,
} from "../api/publicCustomerLinkApi";

interface CustomerSectionFormsProps {
  token: string;
  onInvalidLink: () => void;
}

const statusLabels: Record<SubmissionStatus, string> = {
  Pending: "Väntar på godkännande",
  Approved: "Godkänd",
  Rejected: "Avvisad",
};

// Kunden fyller i Hotell, Resa, Teknik ... Allt sparas som förslag som admin godkänner.
export default function CustomerSectionForms({ token, onInvalidLink }: CustomerSectionFormsProps) {
  const [sections, setSections] = useState<SectionDefinition[]>([]);
  const [sent, setSent] = useState<SentSubmission[]>([]);
  const [activeSection, setActiveSection] = useState("");
  const [values, setValues] = useState<Record<string, string>>({});

  const [isLoading, setIsLoading] = useState(true);
  const [isSending, setIsSending] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);

  useEffect(() => {
    let ignore = false;

    getSubmissionForm(token)
      .then((form) => {
        if (ignore) return;
        setSections(form.sections);
        setSent(form.submissions);
        setActiveSection(form.sections[0]?.section ?? "");
      })
      .catch((err: unknown) => {
        if (ignore) return;
        if (err instanceof InvalidLinkError) {
          onInvalidLink();
        } else {
          setError(err instanceof Error ? err.message : "Något gick fel.");
        }
      })
      .finally(() => {
        if (!ignore) setIsLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, [token, onInvalidLink]);

  const section = sections.find((s) => s.section === activeSection);

  function changeSection(name: string) {
    setActiveSection(name);
    setValues({}); // tomt formulär för den nya sektionen
    setError(null);
    setSuccess(null);
  }

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!section) return;

    // Skicka bara ifyllda fält
    const filled = Object.fromEntries(
      Object.entries(values).filter(([, value]) => value.trim() !== ""),
    );

    if (Object.keys(filled).length === 0) {
      setError("Fyll i minst ett fält.");
      return;
    }

    setIsSending(true);
    setError(null);
    setSuccess(null);

    try {
      const created = await submitSection(token, section.section, filled);
      setSent((prev) => [...created, ...prev]); // nyast först
      setValues({});
      setSuccess("Tack! Informationen har skickats till arrangören.");
    } catch (err) {
      if (err instanceof InvalidLinkError) {
        onInvalidLink();
        return;
      }
      setError(err instanceof Error ? err.message : "Något gick fel.");
    } finally {
      setIsSending(false);
    }
  }

  if (isLoading) {
    return null;
  }

  return (
    <section className="submit-card">
      <h2>Information om evenemanget</h2>
      <p className="submit-muted">
        Välj en del och fyll i det du vet. Arrangören går igenom informationen innan den sparas.
      </p>

      {/* Hotell, Resa, Teknik ... */}
      <div className="submit-tabs" role="tablist">
        {sections.map((s) => (
          <button
            key={s.section}
            type="button"
            role="tab"
            aria-selected={s.section === activeSection}
            className={`submit-tab ${s.section === activeSection ? "is-active" : ""}`}
            onClick={() => changeSection(s.section)}
          >
            {s.section}
          </button>
        ))}
      </div>

      {section && (
        <form onSubmit={handleSubmit} noValidate>
          {section.fields.map((field) => (
            <div key={field.key} className="submit-field">
              <label htmlFor={`field-${field.key}`}>{field.label}</label>
              <input
                id={`field-${field.key}`}
                maxLength={4000}
                value={values[field.key] ?? ""}
                disabled={isSending}
                onChange={(e) => {
                  setValues((prev) => ({ ...prev, [field.key]: e.target.value }));
                  setSuccess(null);
                }}
              />
            </div>
          ))}

          <button type="submit" className="activity-save-button" disabled={isSending}>
            {isSending ? "Skickar..." : `Skicka ${section.section.toLowerCase()}`}
          </button>
        </form>
      )}

      {success && <p className="submit-success" role="status">{success}</p>}
      {error && <p className="submit-error" role="alert">{error}</p>}

      {/* Det kunden redan har skickat */}
      {sent.length > 0 && (
        <>
          <h3 className="submit-sent-title">Skickat</h3>
          <ul className="submit-sent">
            {sent.map((s, index) => (
              <li key={`${s.section}-${s.fieldKey}-${s.submittedAtUtc}-${index}`}>
                <div>
                  <div className="submit-sent-label">
                    {s.section} – {s.label}
                  </div>
                  <div>{s.value}</div>
                </div>
                <span className={`submit-badge is-${s.status.toLowerCase()}`}>
                  {statusLabels[s.status]}
                </span>
              </li>
            ))}
          </ul>
        </>
      )}
    </section>
  );
}