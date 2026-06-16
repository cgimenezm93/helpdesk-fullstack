import { useState } from "react";
import { Link, useParams } from "react-router-dom";
import { useTicket } from "../../hooks/useTicket";
import { Spinner } from "../../components/Spinner";
import { Banner } from "../../components/Banner";
import { Field } from "../../components/Field";
import { PriorityBadge, StatusBadge } from "../../components/Badge";
import { ticketsApi } from "../../api/tickets";
import { ApiError } from "../../api/http";
import { NEXT_STATUSES, STATUS_LABEL, type Status } from "../../types/ticket";
import { validateComment } from "./validation";

const fmt = (iso: string) => new Date(iso).toLocaleString("es-CL", { dateStyle: "medium", timeStyle: "short" });

export function TicketDetailPage() {
  const { id = "" } = useParams();
  const { data, loading, error, notFound, reload, setData } = useTicket(id);

  const [commentText, setCommentText] = useState("");
  const [commentError, setCommentError] = useState<string | undefined>();
  const [actionError, setActionError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function changeStatus(next: Status) {
    setBusy(true); setActionError(null);
    try {
      const updated = await ticketsApi.changeStatus(id, next);
      setData(updated);
    } catch (e) {
      setActionError(e instanceof ApiError ? e.friendly : "No se pudo cambiar el estado.");
    } finally { setBusy(false); }
  }

  async function addComment() {
    const err = validateComment(commentText);
    setCommentError(err);
    if (err) return;

    setBusy(true); setActionError(null);
    try {
      await ticketsApi.addComment(id, commentText.trim());
      setCommentText("");
      reload();
    } catch (e) {
      setActionError(e instanceof ApiError ? e.friendly : "No se pudo agregar el comentario.");
    } finally { setBusy(false); }
  }

  if (loading) return <Spinner label="Cargando ticket..." />;
  if (notFound) return (
    <div className="empty">
      <p>El ticket no existe o fue eliminado.</p>
      <Link to="/" className="btn">Volver al listado</Link>
    </div>
  );
  if (error) return <Banner kind="error" message={error} onRetry={reload} />;
  if (!data) return null;

  return (
    <section className="detail">
      <Link to="/" className="link">Volver al listado</Link>

      <header className="detail__header">
        <h1>{data.title}</h1>
        <div className="detail__badges">
          <PriorityBadge value={data.priority} />
          <StatusBadge value={data.status} />
        </div>
      </header>

      <p className="detail__desc">{data.description}</p>
      <p className="muted">
        Creado por {data.createdBy} el {fmt(data.createdAt)}
        {data.updatedAt && ` - Actualizado el ${fmt(data.updatedAt)}`}
      </p>

      {actionError && <Banner kind="error" message={actionError} onClose={() => setActionError(null)} />}

      <div className="detail__status">
        <span>Cambiar estado:</span>
        {NEXT_STATUSES[data.status].length === 0 && <span className="muted">Estado terminal (cerrado).</span>}
        {NEXT_STATUSES[data.status].map((s) => (
          <button key={s} className="btn btn--primary" disabled={busy} onClick={() => changeStatus(s)}>
            {STATUS_LABEL[s]}
          </button>
        ))}
      </div>

      <h2>Comentarios ({data.comments.length})</h2>
      <ul className="comments">
        {data.comments.length === 0 && <li className="muted">Sin comentarios aun.</li>}
        {data.comments.map((c) => (
          <li key={c.id} className="comment">
            <p>{c.text}</p>
            <span className="muted">{c.createdBy} - {fmt(c.createdAt)}</span>
          </li>
        ))}
      </ul>

      <div className="comment-form">
        <Field id="comment" label="Nuevo comentario" error={commentError}>
          <textarea id="comment" rows={3} value={commentText} maxLength={1000}
            onChange={(e) => setCommentText(e.target.value)} />
        </Field>
        <button className="btn btn--primary" disabled={busy} onClick={addComment}>
          {busy ? "Enviando..." : "Comentar"}
        </button>
      </div>
    </section>
  );
}
