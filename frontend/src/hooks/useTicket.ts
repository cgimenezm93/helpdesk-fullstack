import { useCallback, useEffect, useState } from "react";
import { ticketsApi } from "../api/tickets";
import { ApiError } from "../api/http";
import type { TicketDetail } from "../types/ticket";

interface State {
  data: TicketDetail | null;
  loading: boolean;
  error: string | null;
  notFound: boolean;
}

export function useTicket(id: string) {
  const [state, setState] = useState<State>({ data: null, loading: true, error: null, notFound: false });
  const [reloadKey, setReloadKey] = useState(0);
  const reload = useCallback(() => setReloadKey((k) => k + 1), []);

  useEffect(() => {
    const controller = new AbortController();
    setState((s) => ({ ...s, loading: true, error: null, notFound: false }));

    ticketsApi
      .getById(id, controller.signal)
      .then((data) => setState({ data, loading: false, error: null, notFound: false }))
      .catch((e) => {
        if (e?.name === "AbortError") return;
        const notFound = e instanceof ApiError && e.status === 404;
        const msg = e instanceof ApiError ? e.friendly : "Error al cargar el ticket.";
        setState({ data: null, loading: false, error: notFound ? null : msg, notFound });
      });

    return () => controller.abort();
  }, [id, reloadKey]);

  const setData = useCallback((data: TicketDetail) => setState((s) => ({ ...s, data })), []);

  return { ...state, reload, setData };
}
