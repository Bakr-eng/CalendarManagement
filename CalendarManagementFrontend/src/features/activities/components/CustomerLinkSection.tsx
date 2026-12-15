import { useEffect, useState } from "react";
import {
  buildCustomerLinkUrl,
  createCustomerLink,
  deleteCustomerLink,
  getCustomerLink,
  type CustomerLink,
} from "../services/customerLinkService";
import "./CustomerLinkSection.css";

interface CustomerLinkSectionProps {
  activityId: number;
}

// Visas bara för Admin (se ActivityDetailsPage)
export default function CustomerLinkSection({ activityId }: CustomerLinkSectionProps) {
  const [link, setLink] = useState<CustomerLink | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isWorking, setIsWorking] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [copied, setCopied] = useState(false);

  // Hämta en befintlig länk när sidan öppnas
  useEffect(() => {
    let ignore = false;

    getCustomerLink(activityId)
      .then((data) => {
        if (!ignore) setLink(data);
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
  }, [activityId]);

  async function handleCreate() {
    // Finns det redan en länk slutar den fungera – fråga först
    if (link && !window.confirm("Skapa en ny länk? Den gamla länken slutar fungera.")) {
      return;
    }

    setIsWorking(true);
    setError(null);

    try {
      setLink(await createCustomerLink(activityId));
      setCopied(false);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Något gick fel");
    } finally {
      setIsWorking(false);
    }
  }

  async function handleClose() {
    if (!window.confirm("Stänga länken? Kunden kan inte använda den längre.")) {
      return;
    }

    setIsWorking(true);
    setError(null);

    try {
      await deleteCustomerLink(activityId);
      setLink(null);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Något gick fel");
    } finally {
      setIsWorking(false);
    }
  }

  async function handleCopy() {
    if (!link) return;

    try {
      await navigator.clipboard.writeText(buildCustomerLinkUrl(link.token));
      setCopied(true);
    } catch {
      setError("Kunde inte kopiera. Markera länken och kopiera med Ctrl+C.");
    }
  }

  if (isLoading) {
    return <p className="customer-link-loading">Laddar kundlänk...</p>;
  }

  return (
    <section className="customer-link">
      <h3>Kundlänk</h3>
      <p className="customer-link-help">
        Skapa länken.
        <br />
        Länken gäller i 7 dagar.
        </p>

      {link ? (
        <>
          {/* readOnly + onFocus: lätt att markera och kopiera för hand också */}
          <input
            className="customer-link-url"
            type="text"
            readOnly
            value={buildCustomerLinkUrl(link.token)}
            onFocus={(e) => e.target.select()}
            aria-label="Kundlänk"
          />

          <p className="customer-link-expires">
            Gäller till {formatDate(link.expiresAtUtc)}
          </p>

          <div className="customer-link-actions">
            <button type="button" className="activity-save-button" onClick={handleCopy}>
              {copied ? "Kopierad ✓" : "Kopiera länk"}
            </button>
            <button
              type="button"
              className="customer-link-secondary"
              onClick={handleCreate}
              disabled={isWorking}
            >
              Skapa ny länk
            </button>
            <button
              type="button"
              className="customer-link-danger"
              onClick={handleClose}
              disabled={isWorking}
            >
              Stäng länk
            </button>
          </div>
        </>
      ) : (
        <div className="customer-link-actions">
          <button
            type="button"
            className="activity-save-button"
            onClick={handleCreate}
            disabled={isWorking}
          >
            {isWorking ? "Skapar..." : "Skapa kundlänk"}
          </button>
        </div>
      )}

      {error && (
        <p className="customer-link-error" role="alert">
          {error}
        </p>
      )}
    </section>
  );
}

// Backend skickar UTC utan "Z" – lägg till det så att tiden blir rätt i svensk tid
function formatDate(utc: string) {
  const date = new Date(utc.endsWith("Z") ? utc : `${utc}Z`);
  return date.toLocaleString("sv-SE", { dateStyle: "medium", timeStyle: "short" });
}