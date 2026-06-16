import { useCallback, useEffect, useState } from "react";
import { ticketsApi } from "../api/tickets";
import { ApiError } from "../api/http";
import type { PagedResult, TicketFilters, TicketListItem } from "../types/ticket";

interface State {
  data: PagedResult<TicketListItem> | null;
  loading: boolean;
  error: string | null;
}

export function useTickets(filters: TicketFilters) {
  const [state, setState] = useState<State>({ data: null, loading: true, error: null });
  const [reloadKey, setReloadKey] = useState(0);
  const reload = useCallback(() => setReloadKey((k) => k + 1), []);

  useEffect(() => {
    const controller = new AbortController();
    setState((s) => ({ ...s, loading: true, error: null }));

    ticketsApi
      .list(filters, controller.signal)
      .then((data) => setState({ data, loading: false, error: null }))
      .catch((e) => {
        if (e?.name === "AbortError") return;
        const msg = e instanceof ApiError ? e.friendly : "Error al cargar los tickets.";
        setState({ data: null, loading: false, error: msg });
      });

    return () => controller.abort();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [JSON.stringify(filters), reloadKey]);

  return { ...state, reload };
}
