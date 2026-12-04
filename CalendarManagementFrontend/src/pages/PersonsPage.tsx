import { useState } from "react";
import { Navigate } from "react-router-dom";
import "../styles/form.css";
import { Modal } from "../components/ui/Modal";
import { useAuth } from "../features/auth/authContext";
import { PersonDetails } from "../features/persons/components/PersonDetails";
import { PersonForm } from "../features/persons/components/PersonForm";
import { PersonList } from "../features/persons/components/PersonList";
import { usePersons } from "../features/persons/hooks/usePersons";
import type { Person } from "../features/persons/types/person";

function PersonsPage() {
  const { isAdmin } = useAuth();
  const { persons, isLoading, error, addPerson, resetPersonPassword } = usePersons();

  const [selectedPerson, setSelectedPerson] = useState<Person | null>(null);
  const [isCreating, setIsCreating] = useState(false);

  // Sidan är bara för Admin (backend skyddar också skapa och återställ)
  if (!isAdmin) {
    return <Navigate to="/" replace />;
  }

  return (
    <div>
      <div className="page-header">
        <h1>Personer</h1>
        <button type="button" className="page-add-button" onClick={() => setIsCreating(true)}>
          + Lägg till person
        </button>
      </div>

      {isLoading && <p>Laddar personer...</p>}
      {error && <p role="alert">{error}</p>}
      {!isLoading && !error && <PersonList persons={persons} onSelect={setSelectedPerson} />}

      {isCreating && (
        <Modal title="Ny person" onClose={() => setIsCreating(false)}>
          <PersonForm
            onSubmit={async (request) => {
              await addPerson(request);
              setIsCreating(false);
            }}
            onCancel={() => setIsCreating(false)}
          />
        </Modal>
      )}

      {selectedPerson && (
        <Modal title={selectedPerson.name} onClose={() => setSelectedPerson(null)}>
          <PersonDetails
            // key: ny person = nytt komponent-tillstånd (inget gammalt lösenord kvar)
            key={selectedPerson.id}
            person={selectedPerson}
            onResetPassword={() => resetPersonPassword(selectedPerson.id)}
          />
        </Modal>
      )}
    </div>
  );
}

export default PersonsPage;