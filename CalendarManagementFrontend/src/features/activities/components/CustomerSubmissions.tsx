import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import "../../../styles/form.css";
import "./CustomerSubmissions.css";

type CustomerSubmission = {
  id: number;
  activityId: number;
  section: string;
  fieldKey: string;
  value: string;
  status: string;
};

export default function CustomerSubmissions() {
  const { id } = useParams();

  const [submissions, setSubmissions] = useState<CustomerSubmission[]>([]);
  const [loading, setLoading] = useState(true);

  const [section, setSection] = useState("");
  const [fieldKey, setFieldKey] = useState("");
  const [value, setValue] = useState("");
  const fieldOptions: Record<string, string[]> = {
  Hotell: [
    "Hotellnamn",
    "Adress",
    "Incheckning",
    "Utcheckning"
  ],
  Resa: [
    "Flygnummer",
    "Avgångstid",
    "Ankomsttid"
  ],
  Kontakt: [
    "Kontaktperson",
    "Telefon",
    "E-post"
  ],
  Teknik: [
    "Ljud",
    "Ljus",
    "Övrigt"
  ],
  Plats: [
    "Platsnamn",
    "Adress",
    "Stad"
  ]
};

  async function createSubmission(
    event: React.FormEvent
  ) {
    event.preventDefault();

    try {
      const response = await fetch(
        "/api/customer-submissions",
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json"
          },
          body: JSON.stringify({
            activityId: Number(id),
            section,
            fieldKey,
            value
          })
        }
      );

      if (!response.ok) {
        throw new Error("Kunde inte skapa submission.");
      }

      const created: CustomerSubmission =
        await response.json();

      setSubmissions(previous => [
        ...previous,
        created
      ]);

      setSection("");
      setFieldKey("");
      setValue("");
    } catch (error) {
      console.error(error);
    }
  }
async function approveSubmission(id: number) {
  await fetch(
    `/api/customer-submissions/${id}/approve`,
    {
      method: "PUT"
    }
  );

  setSubmissions(previous =>
    previous.map(submission =>
      submission.id === id
        ? { ...submission, status: "Approved" }
        : submission
    )
  );
}

async function rejectSubmission(id: number) {
  await fetch(
    `/api/customer-submissions/${id}/reject`,
    {
      method: "PUT"
    }
  );

  setSubmissions(previous =>
    previous.map(submission =>
      submission.id === id
        ? { ...submission, status: "Rejected" }
        : submission
    )
  );
}
  useEffect(() => {
    async function loadSubmissions() {
      try {
        const response = await fetch(
          `/api/customer-submissions/${id}`
        );

        if (!response.ok) {
          throw new Error(
            "Kunde inte hämta submissions."
          );
        }

        const data: CustomerSubmission[] =
          await response.json();

        setSubmissions(data);
      } catch (error) {
        console.error(error);
      } finally {
        setLoading(false);
      }
    }

    void loadSubmissions();
  }, [id]);

  if (loading) {
    return <p>Laddar submissions...</p>;
  }

  return (
    <section>
      <h1>Kundinskickningar</h1>

      <form
        className="form"
        onSubmit={createSubmission}
      >
        <div className="form-field">
          <label>Sektion</label>

          <select
  value={section}
  onChange={e => {
    setSection(e.target.value);
    setFieldKey("");
  }}

          >
            <option value="">Välj sektion</option>
            <option value="Hotell">Hotell</option>
            <option value="Resa">Resa</option>
            <option value="Teknik">Teknik</option>
            <option value="Kontakt">Kontakt</option>
            <option value="Plats">Plats</option>
          </select>
        </div>

        <div className="form-field">
  <label>Rubrik</label>

  <select
    value={fieldKey}
    onChange={e => setFieldKey(e.target.value)}
  >
    <option value="">
      Välj rubrik
    </option>

    {(fieldOptions[section] ?? []).map(
      option => (
        <option
          key={option}
          value={option}
        >
          {option}
        </option>
      )
    )}
  </select>
</div>

        <div className="form-field">
          <label>Information</label>

          <input
            type="text"
            value={value}
            onChange={e => setValue(e.target.value)}
          />
        </div>

        <button
          type="submit"
          className="form-submit"
        >
            Skicka in
        </button>
      </form>

      <h2>Kundens inskickade information</h2>

      {submissions.length === 0 ? (
        <p>Inga submissions hittades.</p>
      ) : (
        submissions.map(submission => (
          <div
  key={submission.id}
  className="submission-card"
>
  <h3>{submission.section}</h3>

  <div className="submission-title">
    {submission.fieldKey}
  </div>

  <div className="submission-value">
    {submission.value}
  </div>
  <div className="submission-status">
  Status: {submission.status}
  <div className="submission-actions">
  <button
  onClick={() => approveSubmission(submission.id)}
>
  Godkänn
</button>

<button
  onClick={() => rejectSubmission(submission.id)}
>
  Avvisa
</button>
</div>
</div>
</div>

        ))
      )}
    </section>
  );
}