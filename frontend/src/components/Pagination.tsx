export function Pagination({
  page, totalPages, pageSize, onPageChange, onPageSizeChange,
}: {
  page: number;
  totalPages: number;
  pageSize: number;
  onPageChange: (p: number) => void;
  onPageSizeChange: (s: number) => void;
}) {
  return (
    <div className="pagination">
      <button className="btn" disabled={page <= 1} onClick={() => onPageChange(page - 1)}>Anterior</button>
      <span className="pagination__info">Pagina {page} de {Math.max(totalPages, 1)}</span>
      <button className="btn" disabled={page >= totalPages} onClick={() => onPageChange(page + 1)}>Siguiente</button>

      <label className="pagination__size">
        Por pagina:
        <select value={pageSize} onChange={(e) => onPageSizeChange(Number(e.target.value))}>
          {[10, 20, 50].map((n) => <option key={n} value={n}>{n}</option>)}
        </select>
      </label>
    </div>
  );
}
