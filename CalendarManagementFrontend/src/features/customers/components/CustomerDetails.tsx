import { customerTypeLabels, identityNumberLabels, type Customer } from "../types/customer";

interface CustomerDetailsProps {
  customer: Customer;
  // Skickas bara in för Admin – annars visas inga knappar
  onEdit?: () => void;
  onDelete?: () => void;
}

export function CustomerDetails({ customer, onEdit, onDelete }: CustomerDetailsProps) {
  return (
    <>
      <dl className="details-list">
        <dt>Namn</dt>
        <dd>{customer.name}</dd>

        <dt>Kundtyp</dt>
        <dd>{customerTypeLabels[customer.customerType]}</dd>

        <dt>{identityNumberLabels[customer.customerType]}</dt>
        <dd>{customer.identityNumber ?? "–"}</dd>

        <dt>Kontaktperson</dt>
        <dd>{customer.contactPerson ?? "–"}</dd>

        <dt>E-post</dt>
        <dd>{customer.email ?? "–"}</dd>

        <dt>Telefon</dt>
        <dd>{customer.phone ?? "–"}</dd>
      </dl>

      {onEdit && onDelete && (
        <div className="modal-actions">
          <button type="button" className="modal-button modal-button-primary" onClick={onEdit}>
            Uppdatera
          </button>
          <button type="button" className="modal-button modal-button-danger" onClick={onDelete}>
            Ta bort
          </button>
        </div>
      )}
    </>
  );
}