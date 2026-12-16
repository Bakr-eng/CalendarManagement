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

type Props = {
  onSubmissionUpdated: () => void;
};

export default function CustomerSubmissions({
  onSubmissionUpdated,
}: Props) {
  const { id } = useParams();
  const [submissions, setSubmissions] = useState<CustomerSubmission[]>([]);
  const [loading, setLoading] = useState(true);
 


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
      <h1>Kundens inskickade information</h1>

      

      <h2>Inskickningar</h2>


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