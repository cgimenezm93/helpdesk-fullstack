import { useState } from "react";
import { Modal } from "../../components/Modal";
import { Field } from "../../components/Field";
import { Banner } from "../../components/Banner";
import { Priority, PRIORITY_LABEL } from "../../types/ticket";
import { ticketsApi, type TicketInput } from "../../api/tickets";
import { ApiError } from "../../api/http";
import { validateTicket, type Errors } from "./validation";

export function CreateTicketModal({ onClose, onCreated }: { onClose: () => void; onCreated: () => void }) {
  const [form, setForm] = useState<TicketInput>({ title: "", description: "", priority: Priority.Medium });
  const [errors, setErrors] = useState<Errors>({});
  const [serverError, setServerError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const update = (patch: Partial<TicketInput>) => setForm((f) => ({ ...f, ...patch }));

  async function handleSubmit() {
    const v = validateTicket(form);
    setErrors(v);
    if (Object.keys(v).length > 0) return;

    setSubmitting(true);
    setServerError(null);
    try {
      await ticketsApi.create({ ...form, title: form.title.trim(), description: form.description.trim() });
      onCreated();
      onClose();
    } catch (e) {
      if (e instanceof ApiError && e.fieldErrors) {
        const mapped: Errors = {};
        for (const [key, msgs] of Object.entries(e.fieldErrors)) {
          const field = key.toLowerCase() as keyof TicketInput;
          mapped[field] = msgs[0];
        }
        setErrors(mapped);
      } else {
        setServerError(e instanceof ApiError ? e.friendly : "No se pudo crear el ticket.");
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <Modal title="Nuevo ticket" onClose={onClose}>
      {serverError && <Banner kind="error" message={serverError} onClose={() => setServerError(null)} />}

      <Field id="title" label="Titulo" error={errors.title}>
        <input id="title" value={form.title} maxLength={120}
          aria-invalid={!!errors.title} aria-describedby={errors.title ? "title-error" : undefined}
          onChange={(e) => update({ title: e.target.value })} />
      </Field>

      <Field id="description" label="Descripcion" error={errors.description}>
        <textarea id="description" rows={5} value={form.description} maxLength={2000}
          aria-invalid={!!errors.description} aria-describedby={errors.description ? "description-error" : undefined}
          onChange={(e) => update({ description: e.target.value })} />
      </Field>

      <Field id="priority" label="Prioridad" error={errors.priority}>
        <select id="priority" value={form.priority} onChange={(e) => update({ priority: e.target.value as Priority })}>
          {Object.values(Priority).map((p) => <option key={p} value={p}>{PRIORITY_LABEL[p]}</option>)}
        </select>
      </Field>

      <div className="modal__footer">
        <button className="btn btn--ghost" onClick={onClose} disabled={submitting}>Cancelar</button>
        <button className="btn btn--primary" onClick={handleSubmit} disabled={submitting}>
          {submitting ? "Creando..." : "Crear ticket"}
        </button>
      </div>
    </Modal>
  );
}
