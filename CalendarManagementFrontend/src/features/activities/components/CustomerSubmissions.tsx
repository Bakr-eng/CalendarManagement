import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import "../../../styles/form.css";
import "./CustomerSubmissions.css";
import { useAuth } from "../../auth/authContext";


type CustomerSubmission = {
  id: number;
  activityId: number;
  section: string;
  fieldKey: string;
  value: string;
  status: string;
};

type Props = {
  onSubmissionUpdated: () => void;
};

export default function CustomerSubmissions({
  onSubmissionUpdated,
}: Props) {
  const { id } = useParams();
  const { isCustomer } = useAuth();

  const [submissions, setSubmissions] = useState<CustomerSubmission[]>([]);
  const [loading, setLoading] = useState(true);

  const [section, setSection] = useState("");
  const [fieldKey, setFieldKey] = useState("");
  const [value, setValue] = useState("");
 const fieldOptions: Record<
  string,
  { key: string; label: string }[]
> = {
  Hotell: [
    { key: "hotelName", label: "Hotellnamn" },
    { key: "hotelAddress", label: "Adress" },
    { key: "checkInTime", label: "Incheckningstid" }
  ],

  Dagschema: [
    { key: "startTime", label: "Starttid" },
    { key: "endTime", label: "Sluttid" },
    { key: "scheduleNotes", label: "Beskrivning" }
  ],

  Resa: [
    { key: "departure", label: "Avreseplats" },
    { key: "destination", label: "Destination" },
    { key: "transport", label: "Transport" }
  ],

  Teknik: [
    { key: "equipment", label: "Utrustning" },
    { key: "sound", label: "Ljud" },
    { key: "lighting", label: "Ljus" }
  ],

  Kontakt: [
    { key: "contactName", label: "Kontaktperson" },
    { key: "contactPhone", label: "Telefonnummer" },
    { key: "contactEmail", label: "E-post" }
  ],

  Plats: [
    { key: "venueName", label: "Arenanamn" },
    { key: "venueAddress", label: "Adress" },
    { key: "loadInTime", label: "Inlastningstid" }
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
  onSubmissionUpdated();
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
  onSubmissionUpdated();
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
      <h1>
  {isCustomer
    ? "Information till arrangören"
    : "Kundens inskickade information"}
</h1>

      {isCustomer && (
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
      key={option.key}
      value={option.key}
    >
      {option.label}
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
      )}

      <h2>
  {isCustomer
    ? "Skickad information"
    : "Inskickningar"}
</h2>


      {submissions.length === 0 ? (
        <p>Inga submissions hittades.</p>
      ) : (
        submissions.map(submission => (
         <div
  key={submission.id}
  className={`submission-card status-${submission.status.toLowerCase()}`}
>

  <h3>{submission.section}</h3>

  <div className="submission-title">
    {submission.fieldKey}
  </div>

  <div className="submission-value">
    {submission.value}
  </div>

  <div
  className={`submission-status status-${submission.status.toLowerCase()}`}
>
  Status:
  {submission.status === "Approved"
    ? " Godkänd"
    : submission.status === "Rejected"
    ? " Avvisad"
    : " Väntar"}


    {!isCustomer && (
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
    )}
  </div>
</div>
        ))
      )}
    </section>
  );
}