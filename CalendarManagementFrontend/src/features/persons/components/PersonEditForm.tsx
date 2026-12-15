import { useState, type SubmitEvent } from "react";
import type { Person, UpdatePersonRequest } from "../types/person";
import "../../../styles/form.css";

interface PersonEditFormProps {
  person: Person;
  onSubmit: (request: UpdatePersonRequest) => Promise<void>;
  onCancel: () => void;
}

// Ändra namn (alla) och e-post (bara personal).
// Typ, roll och lösenord ändras inte här – lösenord har en egen knapp.
export function PersonEditForm({ person, onSubmit, onCancel }: PersonEditFormProps) {
  const [name, setName] = useState(person.name);
  const [email, setEmail] = useState(person.email ?? "");
  const [error, setError] = useState<string | null>(null);
  const [isSaving, setIsSaving] = useState(false);

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!name.trim()) {
      setError("Namn måste fyllas i.");
      return;
    }

    if (person.isStaff && !email.trim()) {
      setError("E-post måste fyllas i för personal.");
      return;
    }

    setIsSaving(true);
    setError(null);

    try {
      await onSubmit(
        person.isStaff ? { name: name.trim(), email: email.trim() } : { name: name.trim() },
      );
    } catch (err) {
      // T.ex. "E-posten används redan av ett annat konto."
      setError(err instanceof Error ? err.message : "Något gick fel");
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className="form" noValidate>
      <div className="form-field">
        <label htmlFor="edit-person-name">
          Namn <span className="form-required">*</span>
        </label>
        <input id="edit-person-name" value={name} onChange={(e) => setName(e.target.value)} />
      </div>

      {person.isStaff && (
        <div className="form-field">
          <label htmlFor="edit-person-email">
            E-post <span className="form-required">*</span>
          </label>
          <input
            id="edit-person-email"
            type="email"
            autoComplete="off"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
          <small>Personen loggar in med den nya e-posten efter ändringen.</small>
        </div>
      )}

      {error && (
        <p className="form-error" role="alert">
          {error}
        </p>
      )}

      <div className="form-actions">
        <button type="submit" className="form-submit" disabled={isSaving}>
          {isSaving ? "Sparar..." : "Spara"}
        </button>
        <button type="button" className="form-cancel" onClick={onCancel}>
          Avbryt
        </button>
      </div>
    </form>
  );
}