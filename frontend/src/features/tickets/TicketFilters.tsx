import { Priority, PRIORITY_LABEL, Status, STATUS_LABEL, type TicketFilters } from "../../types/ticket";

interface Props {
  filters: TicketFilters;
  search: string;
  onSearchChange: (q: string) => void;
  onChange: (patch: Partial<TicketFilters>) => void;
  onClear: () => void;
}

export function TicketFiltersBar({ filters, search, onSearchChange, onChange, onClear }: Props) {
  return (
    <div className="filters">
      <div className="field">
        <label htmlFor="q">Buscar</label>
        <input
          id="q"
          type="search"
          placeholder="Titulo o descripcion..."
          value={search}
          onChange={(e) => onSearchChange(e.target.value)}
        />
      </div>

      <div className="field">
        <label htmlFor="status">Estado</label>
        <select
          id="status"
          value={filters.status ?? ""}
          onChange={(e) => onChange({ status: (e.target.value || undefined) as Status | undefined, page: 1 })}
        >
          <option value="">Todos</option>
          {Object.values(Status).map((s) => <option key={s} value={s}>{STATUS_LABEL[s]}</option>)}
        </select>
      </div>

      <div className="field">
        <label htmlFor="priority">Prioridad</label>
        <select
          id="priority"
          value={filters.priority ?? ""}
          onChange={(e) => onChange({ priority: (e.target.value || undefined) as Priority | undefined, page: 1 })}
        >
          <option value="">Todas</option>
          {Object.values(Priority).map((p) => <option key={p} value={p}>{PRIORITY_LABEL[p]}</option>)}
        </select>
      </div>

      <button className="btn btn--ghost filters__clear" onClick={onClear}>Limpiar</button>
    </div>
  );
}
