
import { useState, type SubmitEvent } from "react";
import { roleLabels, type CreatePersonRequest, type StaffRole } from "../types/person";
import "../../../styles/form.css";

interface PersonFormProps {
  onSubmit: (request: CreatePersonRequest) => Promise<void>;
  onCancel: () => void;
}

export function PersonForm({ onSubmit, onCancel }: PersonFormProps) {
  const [name, setName] = useState("");
  const [isStaff, setIsStaff] = useState(false);
  const [email, setEmail] = useState("");
  const [role, setRole] = useState<StaffRole>("Employee");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [isSaving, setIsSaving] = useState(false);

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!name.trim()) {
      setError("Namn måste fyllas i.");
      return;
    }

    if (isStaff && (!email.trim() || !password)) {
      setError("E-post och lösenord måste fyllas i för personal.");
      return;
    }

    setIsSaving(true);
    setError(null);

    try {
      // Gäst: skicka bara namnet. Personal: skicka även konto-uppgifterna.
      await onSubmit(
        isStaff
          ? { name, isStaff: true, email: email.trim(), role, password }
          : { name, isStaff: false },
      );
    } catch (err) {
      // T.ex. "Lösenordet måste innehålla en siffra." eller "E-posten används redan ..."
      setError(err instanceof Error ? err.message : "Något gick fel");
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className="form" noValidate>
      <div className="form-field">
        <label htmlFor="person-name">
          Namn <span className="form-required">*</span>
        </label>
        <input id="person-name" value={name} onChange={(e) => setName(e.target.value)} />
      </div>

      <div className="form-field">
        <label htmlFor="person-type">
          Typ <span className="form-required">*</span>
        </label>
        <select
          id="person-type"
          value={isStaff ? "staff" : "guest"}
          onChange={(e) => setIsStaff(e.target.value === "staff")}
        >
          <option value="guest">Gäst – kan vara ansvarig, loggar inte in</option>
          <option value="staff">Personal/Kund – får ett konto och kan logga in</option>
        </select>
      </div>

      {/* Fälten för kontot visas bara för personal */}
      {isStaff && (
        <>
          <div className="form-field">
            <label htmlFor="person-email">
              E-post <span className="form-required">*</span>
            </label>
            <input
              id="person-email"
              type="email"
              autoComplete="off"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>

          <div className="form-field">
            <label htmlFor="person-role">
              Roll <span className="form-required">*</span>
            </label>
            <select
              id="person-role"
              value={role}
              onChange={(e) => setRole(e.target.value as StaffRole)}
            >
              <option value="Employee">{roleLabels.Employee}</option>
              <option value="Admin">{roleLabels.Admin}</option>
              <option value="Customer">{roleLabels.Customer}</option>
            </select>
          </div>

          <div className="form-field">
            <label htmlFor="person-password">
              Tillfälligt lösenord <span className="form-required">*</span>
            </label>
            <input
              id="person-password"
              type="text" // syns medan admin skriver, så att det kan lämnas vidare rätt
              autoComplete="new-password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
            <small>Minst 10 tecken, med stor och liten bokstav, siffra och specialtecken.</small>
          </div>
        </>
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