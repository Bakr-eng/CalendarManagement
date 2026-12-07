import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";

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
      <h1>Customer Submissions</h1>

      <form onSubmit={createSubmission}>
        <input
          type="text"
          placeholder="Sektion"
          value={section}
          onChange={e => setSection(e.target.value)}
        />

        <input
          type="text"
          placeholder="Field Key"
          value={fieldKey}
          onChange={e => setFieldKey(e.target.value)}
        />

        <input
          type="text"
          placeholder="Värde"
          value={value}
          onChange={e => setValue(e.target.value)}
        />

        <button type="submit">
          Skapa submission
        </button>
      </form>

      {submissions.length === 0 ? (
        <p>Inga submissions hittades.</p>
      ) : (
        submissions.map(submission => (
          <div key={submission.id}>
            <strong>{submission.section}</strong>

            <p>{submission.fieldKey}</p>

            <p>{submission.value}</p>

            <p>
              Status: {submission.status}
            </p>
          </div>
        ))
      )}
    </section>
  );
}