// Espejo del contrato del backend. Enums como objetos const para uso en runtime (selects).
export const Priority = {
  Low: "Low",
  Medium: "Medium",
  High: "High",
  Critical: "Critical",
} as const;
export type Priority = (typeof Priority)[keyof typeof Priority];

export const Status = {
  Open: "Open",
  InProgress: "InProgress",
  Resolved: "Resolved",
  Closed: "Closed",
} as const;
export type Status = (typeof Status)[keyof typeof Status];

export interface Comment {
  id: string;
  ticketId: string;
  text: string;
  createdAt: string;
  createdBy: string;
}

export interface TicketListItem {
  id: string;
  title: string;
  priority: Priority;
  status: Status;
  createdAt: string;
  createdBy: string;
  commentsCount: number;
}

export interface TicketDetail {
  id: string;
  title: string;
  description: string;
  priority: Priority;
  status: Status;
  createdAt: string;
  updatedAt: string | null;
  createdBy: string;
  comments: Comment[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface TicketFilters {
  status?: Status;
  priority?: Priority;
  q?: string;
  page: number;
  pageSize: number;
  sortBy: "createdAt" | "priority" | "status" | "title";
  sortDir: "asc" | "desc";
}

// Transiciones permitidas (espejo del dominio). El backend sigue siendo la fuente de verdad.
export const NEXT_STATUSES: Record<Status, Status[]> = {
  Open: ["InProgress"],
  InProgress: ["Resolved", "Open"],
  Resolved: ["Closed", "InProgress"],
  Closed: [],
};

export const PRIORITY_LABEL: Record<Priority, string> = {
  Low: "Baja",
  Medium: "Media",
  High: "Alta",
  Critical: "Critica",
};

export const STATUS_LABEL: Record<Status, string> = {
  Open: "Abierto",
  InProgress: "En progreso",
  Resolved: "Resuelto",
  Closed: "Cerrado",
};
