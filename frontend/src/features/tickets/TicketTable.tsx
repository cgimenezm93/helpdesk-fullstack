import { Link } from "react-router-dom";
import { PriorityBadge, StatusBadge } from "../../components/Badge";
import type { TicketListItem } from "../../types/ticket";

const fmt = (iso: string) => new Date(iso).toLocaleString("es-CL", { dateStyle: "short", timeStyle: "short" });

export function TicketTable({ items }: { items: TicketListItem[] }) {
  if (items.length === 0) {
    return <div className="empty">No hay tickets que coincidan con los filtros.</div>;
  }

  return (
    <div className="table-wrap">
      <table className="table">
        <thead>
          <tr>
            <th>Titulo</th><th>Prioridad</th><th>Estado</th><th>Creado</th><th>Comentarios</th>
          </tr>
        </thead>
        <tbody>
          {items.map((t) => (
            <tr key={t.id}>
              <td data-label="Titulo"><Link to={`/tickets/${t.id}`} className="link">{t.title}</Link></td>
              <td data-label="Prioridad"><PriorityBadge value={t.priority} /></td>
              <td data-label="Estado"><StatusBadge value={t.status} /></td>
              <td data-label="Creado">{fmt(t.createdAt)}</td>
              <td data-label="Comentarios">{t.commentsCount}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
