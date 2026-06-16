import { Priority } from "../../types/ticket";
import type { TicketInput } from "../../api/tickets";

export type Errors = Partial<Record<keyof TicketInput, string>>;

export function validateTicket(input: TicketInput): Errors {
  const errors: Errors = {};
  const title = input.title.trim();
  const description = input.description.trim();

  if (!title) errors.title = "El titulo es obligatorio.";
  else if (title.length < 5 || title.length > 120) errors.title = "El titulo debe tener entre 5 y 120 caracteres.";

  if (!description) errors.description = "La descripcion es obligatoria.";
  else if (description.length < 10 || description.length > 2000) errors.description = "La descripcion debe tener entre 10 y 2000 caracteres.";

  if (!Object.values(Priority).includes(input.priority)) errors.priority = "Prioridad invalida.";

  return errors;
}

export function validateComment(text: string): string | undefined {
  const t = text.trim();
  if (!t) return "El comentario es obligatorio.";
  if (t.length < 2 || t.length > 1000) return "El comentario debe tener entre 2 y 1000 caracteres.";
  return undefined;
}
