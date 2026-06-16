type Kind = "error" | "success" | "info";

export function Banner({
  kind, message, onClose, onRetry,
}: { kind: Kind; message: string; onClose?: () => void; onRetry?: () => void }) {
  return (
    <div className={`banner banner--${kind}`} role={kind === "error" ? "alert" : "status"}>
      <span>{message}</span>
      <span className="banner__actions">
        {onRetry && <button className="btn btn--ghost" onClick={onRetry}>Reintentar</button>}
        {onClose && <button className="btn btn--ghost" aria-label="Cerrar" onClick={onClose}>X</button>}
      </span>
    </div>
  );
}
