import { useState } from "react";
import { roleLabels, type Person } from "../types/person";
import "./PersonDetails.css";

interface PersonDetailsProps {
  person: Person;
  onResetPassword: () => Promise<string>;
  onEdit: () => void;
  // Skickas inte in för ditt eget konto – då visas ingen Ta bort-knapp
  onDelete?: () => void;
}

export function PersonDetails({ person, onResetPassword, onEdit, onDelete }: PersonDetailsProps) {
  // Det nya lösenordet. Finns bara i minnet tills rutan stängs – visas EN gång.
  const [newPassword, setNewPassword] = useState<string | null>(null);
  const [isResetting, setIsResetting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [copied, setCopied] = useState(false);

  async function handleReset() {
    const confirmed = window.confirm(
      `Ge ${person.name} ett nytt lösenord? Det gamla slutar fungera direkt.`,
    );
    if (!confirmed) {
      return;
    }

    setIsResetting(true);
    setError(null);

    try {
      setNewPassword(await onResetPassword());
      setCopied(false);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Något gick fel");
    } finally {
      setIsResetting(false);
    }
  }

  async function handleCopy() {
    if (!newPassword) return;
    await navigator.clipboard.writeText(newPassword);
    setCopied(true);
  }

  return (
    <>
      <dl className="details-list">
        <dt>Namn</dt>
        <dd>{person.name}</dd>

        <dt>Typ</dt>
        <dd>{person.isStaff ? "Personal" : "Gäst"}</dd>

        {person.isStaff && (
          <>
            <dt>E-post</dt>
            <dd>{person.email ?? "–"}</dd>

            <dt>Roll</dt>
            <dd>{person.role ? roleLabels[person.role] : "–"}</dd>

            {/* Lösenordet visas aldrig – det finns bara som hash i databasen */}
            <dt>Lösenord</dt>
            <dd>••••••••••</dd>
          </>
        )}
      </dl>

      {error && (
        <p className="modal-error" role="alert">
          {error}
        </p>
      )}

      {newPassword && (
        <div className="person-new-password" role="status">
          <p>
            <strong>Nytt lösenord:</strong> <code>{newPassword}</code>
          </p>
          <p>Ge det till {person.name}. Det visas bara nu och kan inte tas fram igen.</p>
          <button type="button" className="modal-button" onClick={handleCopy}>
            {copied ? "Kopierat ✓" : "Kopiera"}
          </button>
        </div>
      )}

      {!newPassword && (
        <div className="modal-actions">
          <button type="button" className="modal-button modal-button-primary" onClick={onEdit}>
            Uppdatera
          </button>

          {person.isStaff && (
            <button
              type="button"
              className="modal-button"
              onClick={handleReset}
              disabled={isResetting}
            >
              {isResetting ? "Återställer..." : "Återställ lösenord"}
            </button>
          )}

          {onDelete && (
            <button type="button" className="modal-button modal-button-danger" onClick={onDelete}>
              Ta bort
            </button>
          )}
        </div>
      )}
    </>
  );
}