import { useState } from "react";
import { Navigate } from "react-router-dom";
import "../styles/form.css";
import { Modal } from "../components/ui/Modal";
import { useAuth } from "../features/auth/authContext";
import { PersonDetails } from "../features/persons/components/PersonDetails";
import { PersonEditForm } from "../features/persons/components/PersonEditForm";
import { PersonForm } from "../features/persons/components/PersonForm";
import { PersonList } from "../features/persons/components/PersonList";
import { usePersons } from "../features/persons/hooks/usePersons";
import type { Person } from "../features/persons/types/person";

function PersonsPage() {
  const { user, isAdmin } = useAuth();
  const { persons, isLoading, error, addPerson, editPerson, removePerson, resetPersonPassword } =
    usePersons();

  // Personen som visas i rutan, eller null om rutan är stängd
  const [selectedPerson, setSelectedPerson] = useState<Person | null>(null);
  // false = visa detaljer, true = visa formuläret för att uppdatera
  const [isEditing, setIsEditing] = useState(false);
  const [deleteError, setDeleteError] = useState<string | null>(null);
  const [isCreating, setIsCreating] = useState(false);

  // Sidan är bara för Admin (backend skyddar också skapa, ändra, ta bort och återställ)
  if (!isAdmin) {
    return <Navigate to="/" replace />;
  }

  function openDetails(person: Person) {
    setSelectedPerson(person);
    setIsEditing(false);
    setDeleteError(null);
  }

  function closeModal() {
    setSelectedPerson(null);
    setIsEditing(false);
    setDeleteError(null);
  }

  async function handleDelete(person: Person) {
    const message = person.isStaff
      ? `Vill du ta bort ${person.name}? Kontot tas också bort och personen kan inte logga in längre.`
      : `Vill du ta bort ${person.name}?`;

    if (!window.confirm(`${message}\nAktiviteter där personen är ansvarig får ingen ansvarig.`)) {
      return;
    }

    try {
      await removePerson(person.id);
      closeModal();
    } catch (err) {
      setDeleteError(err instanceof Error ? err.message : "Något gick fel");
    }
  }

  // Ditt eget konto kan inte tas bort (då finns ingen admin kvar som kan logga in)
  const isOwnAccount =
    selectedPerson?.appUserId != null && selectedPerson.appUserId === user?.id;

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
      {!isLoading && !error && <PersonList persons={persons} onSelect={openDetails} />}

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
        <Modal
          title={isEditing ? "Uppdatera person" : selectedPerson.name}
          onClose={closeModal}
        >
          {deleteError && (
            <p className="modal-error" role="alert">
              {deleteError}
            </p>
          )}

          {isEditing ? (
            <PersonEditForm
              person={selectedPerson}
              onSubmit={async (request) => {
                const updated = await editPerson(selectedPerson.id, request);
                // Tillbaka till detaljerna, med de nya värdena
                setSelectedPerson(updated);
                setIsEditing(false);
              }}
              onCancel={() => setIsEditing(false)}
            />
          ) : (
            <PersonDetails
              // key: ny person = nytt komponent-tillstånd (inget gammalt lösenord kvar)
              key={selectedPerson.id}
              person={selectedPerson}
              onResetPassword={() => resetPersonPassword(selectedPerson.id)}
              onEdit={() => {
                setDeleteError(null);
                setIsEditing(true);
              }}
              onDelete={isOwnAccount ? undefined : () => handleDelete(selectedPerson)}
            />
          )}
        </Modal>
      )}
    </div>
  );
}

export default PersonsPage;