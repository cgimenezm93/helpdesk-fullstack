import { useMemo, useState } from "react";
import { useTickets } from "../../hooks/useTickets";
import { useDebounce } from "../../hooks/useDebounce";
import { Spinner } from "../../components/Spinner";
import { Banner } from "../../components/Banner";
import { Pagination } from "../../components/Pagination";
import { TicketFiltersBar } from "./TicketFilters";
import { TicketTable } from "./TicketTable";
import { CreateTicketModal } from "./CreateTicketModal";
import type { TicketFilters } from "../../types/ticket";

const INITIAL: TicketFilters = { page: 1, pageSize: 20, sortBy: "createdAt", sortDir: "desc" };

export function TicketsPage() {
  const [filters, setFilters] = useState<TicketFilters>(INITIAL);
  const [search, setSearch] = useState("");
  const [showCreate, setShowCreate] = useState(false);

  const debouncedSearch = useDebounce(search, 400);
  const effectiveFilters = useMemo<TicketFilters>(
    () => ({ ...filters, q: debouncedSearch || undefined }),
    [filters, debouncedSearch],
  );

  const { data, loading, error, reload } = useTickets(effectiveFilters);

  const patch = (p: Partial<TicketFilters>) => setFilters((f) => ({ ...f, ...p }));
  const clear = () => { setFilters(INITIAL); setSearch(""); };

  return (
    <section>
      <header className="page-header">
        <h1>Tickets de soporte</h1>
        <button className="btn btn--primary" onClick={() => setShowCreate(true)}>+ Nuevo ticket</button>
      </header>

      <TicketFiltersBar
        filters={filters}
        search={search}
        onSearchChange={(q) => { setSearch(q); patch({ page: 1 }); }}
        onChange={patch}
        onClear={clear}
      />

      {error && <Banner kind="error" message={error} onRetry={reload} />}
      {loading && <Spinner label="Cargando tickets..." />}

      {!loading && !error && data && (
        <>
          <TicketTable items={data.items} />
          <Pagination
            page={data.page}
            totalPages={data.totalPages}
            pageSize={data.pageSize}
            onPageChange={(page) => patch({ page })}
            onPageSizeChange={(pageSize) => patch({ pageSize, page: 1 })}
          />
          <p className="muted">{data.totalItems} ticket(s) en total.</p>
        </>
      )}

      {showCreate && <CreateTicketModal onClose={() => setShowCreate(false)} onCreated={reload} />}
    </section>
  );
}
