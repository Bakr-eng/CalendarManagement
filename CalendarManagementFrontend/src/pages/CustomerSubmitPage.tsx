import { useCallback, useEffect, useState, type ChangeEvent, type ReactNode } from "react";
import { useParams } from "react-router-dom";
import { getActivityTypeLabel } from "../features/activities/activityTypeLabels";
import {getPublicActivity, InvalidLinkError, saveCustomerNotes, uploadCustomerImage,
  type PublicActivity,
  type UploadedImage,
} from "../features/customerLink/api/publicCustomerLinkApi";
import CustomerSectionForms from "../features/customerLink/components/CustomerSectionForms"; 
import "./CustomerSubmitPage.css";

const MAX_IMAGE_SIZE = 10 * 1024 * 1024; // 10 MB – samma som backend
const IMAGE_TYPES = ["image/jpeg", "image/png", "image/webp", "image/gif"];

// Öppen sida för kunden: /submit/:token  (ingen inloggning)
function CustomerSubmitPage() {
  const { token = "" } = useParams();

  const [activity, setActivity] = useState<PublicActivity | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isInvalidLink, setIsInvalidLink] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);

  // Anteckningar
  const [notes, setNotes] = useState("");
  const [isSavingNotes, setIsSavingNotes] = useState(false);
  const [notesSaved, setNotesSaved] = useState(false);
  const [notesError, setNotesError] = useState<string | null>(null);

  // Bilder som laddats upp under det här besöket
  const [uploadedImages, setUploadedImages] = useState<UploadedImage[]>([]);
  const [isUploading, setIsUploading] = useState(false);
  const [imageErrors, setImageErrors] = useState<string[]>([]);

  const handleInvalidLink = useCallback(() => setIsInvalidLink(true), []);

  useEffect(() => {
    let ignore = false;

    getPublicActivity(token)
      .then((data) => {
        if (ignore) return;
        setActivity(data);
        setNotes(data.customerNotes);
      })
      .catch((err: unknown) => {
        if (ignore) return;
        if (err instanceof InvalidLinkError) {
          setIsInvalidLink(true);
        } else {
          setLoadError(err instanceof Error ? err.message : "Något gick fel.");
        }
      })
      .finally(() => {
        if (!ignore) setIsLoading(false);
      });

    return () => {
      ignore = true;
    };
  }, [token]);

  async function handleSaveNotes() {
    setIsSavingNotes(true);
    setNotesError(null);
    setNotesSaved(false);

    try {
      await saveCustomerNotes(token, notes);
      setNotesSaved(true);
    } catch (err) {
      if (err instanceof InvalidLinkError) {
        setIsInvalidLink(true);
        return;
      }
      setNotesError(err instanceof Error ? err.message : "Något gick fel.");
    } finally {
      setIsSavingNotes(false);
    }
  }

  async function handleImagesSelected(event: ChangeEvent<HTMLInputElement>) {
    const files = Array.from(event.target.files ?? []);
    event.target.value = ""; // samma fil kan väljas igen

    if (files.length === 0) return;

    setIsUploading(true);
    setImageErrors([]);
    const errors: string[] = [];

    // En bild i taget – går en fel fortsätter resten
    for (const file of files) {
      // Kontrollera i webbläsaren först (backend kontrollerar också)
      if (!IMAGE_TYPES.includes(file.type)) {
        errors.push(`${file.name}: bara bilder (jpg, png, webp, gif).`);
        continue;
      }
      if (file.size > MAX_IMAGE_SIZE) {
        errors.push(`${file.name}: bilden får vara högst 10 MB.`);
        continue;
      }

      try {
        const uploaded = await uploadCustomerImage(token, file);
        setUploadedImages((prev) => [...prev, uploaded]);
      } catch (err) {
        if (err instanceof InvalidLinkError) {
          setIsInvalidLink(true);
          return;
        }
        errors.push(err instanceof Error ? err.message : `${file.name}: något gick fel.`);
      }
    }

    setImageErrors(errors);
    setIsUploading(false);
  }

  if (isLoading) {
    return <Shell><p className="submit-muted">Laddar...</p></Shell>;
  }

  if (isInvalidLink) {
    return (
      <Shell>
        <section className="submit-card">
          <h2>Länken är inte längre giltig</h2>
          <p className="submit-muted">
            Länken har gått ut eller stängts. Kontakta arrangören för att få en ny länk.
          </p>
        </section>
      </Shell>
    );
  }

  if (loadError || !activity) {
    return (
      <Shell>
        <p className="submit-error" role="alert">{loadError ?? "Något gick fel."}</p>
      </Shell>
    );
  }

  return (
    <Shell>
      {/* ---------- Aktiviteten ---------- */}
      <section className="submit-card">
        <h2>{getActivityTypeLabel(activity.type)}</h2>
        <dl className="submit-details">
          <dt>Datum</dt>
          <dd>{new Date(activity.date).toLocaleDateString("sv-SE", { dateStyle: "long" })}</dd>

          <dt>Plats</dt>
          <dd>
            {activity.locationName
              ? `${activity.locationName}, ${activity.locationCity}`
              : "Inte bestämd ännu"}
          </dd>
        </dl>
        <p className="submit-muted">Länken gäller till {formatUtc(activity.expiresAtUtc)}.</p>
      </section>

      <CustomerSectionForms token={token} onInvalidLink={handleInvalidLink} />

      {/* ---------- Anteckningar ---------- */}
      <section className="submit-card">
        <h2>Anteckningar</h2>
        <p className="submit-muted">Skriv sådant som är bra för arrangören att veta.</p>

        <textarea
          className="submit-textarea"
          rows={8}
          maxLength={50000}
          value={notes}
          disabled={isSavingNotes}
          onChange={(e) => {
            setNotes(e.target.value);
            setNotesSaved(false);
          }}
          aria-label="Anteckningar"
        />

        <div className="submit-actions">
          <button
            type="button"
            className="activity-save-button"
            onClick={handleSaveNotes}
            disabled={isSavingNotes}
          >
            {isSavingNotes ? "Sparar..." : "Spara anteckningar"}
          </button>
          {notesSaved && <span className="submit-success" role="status">Sparat ✓</span>}
        </div>

        {notesError && <p className="submit-error" role="alert">{notesError}</p>}
      </section>

      {/* ---------- Bilder ---------- */}
      <section className="submit-card">
        <h2>Bilder</h2>
        <p className="submit-muted">Till exempel scenskiss eller karta. Jpg, png, webp eller gif, max 10 MB.</p>

        <label className={`submit-upload ${isUploading ? "is-disabled" : ""}`}>
          {isUploading ? "Laddar upp..." : "Välj bilder"}
          <input
            type="file"
            accept="image/jpeg,image/png,image/webp,image/gif"
            multiple
            disabled={isUploading}
            onChange={handleImagesSelected}
          />
        </label>

        {uploadedImages.length > 0 && (
          <ul className="submit-images">
            {uploadedImages.map((image) => (
              <li key={image.id}>✓ {image.fileName}</li>
            ))}
          </ul>
        )}

        {imageErrors.map((message) => (
          <p key={message} className="submit-error" role="alert">{message}</p>
        ))}
      </section>
    </Shell>
  );
}

// Gemensam ram: rubrik + innehåll i mitten
function Shell({ children }: { children: ReactNode }) {
  return (
    <main className="submit-page">
      <header className="submit-header">
        <p className="submit-brand">United Vision</p>
        <h1>Information till arrangören</h1>
      </header>
      {children}
    </main>
  );
}

// Backend skickar UTC utan "Z" – lägg till det så att tiden blir rätt i svensk tid
function formatUtc(utc: string) {
  const date = new Date(utc.endsWith("Z") ? utc : `${utc}Z`);
  return date.toLocaleString("sv-SE", { dateStyle: "medium", timeStyle: "short" });
}

export default CustomerSubmitPage;