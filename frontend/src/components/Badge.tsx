import { PRIORITY_LABEL, STATUS_LABEL, type Priority, type Status } from "../types/ticket";

export function PriorityBadge({ value }: { value: Priority }) {
  return <span className={`badge badge--prio-${value.toLowerCase()}`}>{PRIORITY_LABEL[value]}</span>;
}

export function StatusBadge({ value }: { value: Status }) {
  return <span className={`badge badge--status-${value.toLowerCase()}`}>{STATUS_LABEL[value]}</span>;
}
