import { request } from "./http";
import type {
  Comment, PagedResult, Priority, Status, TicketDetail, TicketFilters, TicketListItem,
} from "../types/ticket";

function toQueryString(f: TicketFilters): string {
  const p = new URLSearchParams();
  if (f.status) p.set("status", f.status);
  if (f.priority) p.set("priority", f.priority);
  if (f.q?.trim()) p.set("q", f.q.trim());
  p.set("page", String(f.page));
  p.set("pageSize", String(f.pageSize));
  p.set("sortBy", f.sortBy);
  p.set("sortDir", f.sortDir);
  return p.toString();
}

export interface TicketInput {
  title: string;
  description: string;
  priority: Priority;
}

export const ticketsApi = {
  list: (f: TicketFilters, signal?: AbortSignal) =>
    request<PagedResult<TicketListItem>>(`/tickets?${toQueryString(f)}`, { signal }),

  getById: (id: string, signal?: AbortSignal) =>
    request<TicketDetail>(`/tickets/${id}`, { signal }),

  create: (input: TicketInput) =>
    request<TicketDetail>("/tickets", { method: "POST", body: input }),

  update: (id: string, input: TicketInput) =>
    request<TicketDetail>(`/tickets/${id}`, { method: "PUT", body: input }),

  changeStatus: (id: string, status: Status) =>
    request<TicketDetail>(`/tickets/${id}/status`, { method: "PATCH", body: { status } }),

  listComments: (id: string, signal?: AbortSignal) =>
    request<Comment[]>(`/tickets/${id}/comments`, { signal }),

  addComment: (id: string, text: string) =>
    request<Comment>(`/tickets/${id}/comments`, { method: "POST", body: { text } }),
};
