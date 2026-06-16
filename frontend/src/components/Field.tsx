import type { ReactNode } from "react";

interface BaseProps {
  id: string;
  label: string;
  error?: string;
  children: ReactNode;
}

export function Field({ id, label, error, children }: BaseProps) {
  return (
    <div className={`field ${error ? "field--invalid" : ""}`}>
      <label htmlFor={id}>{label}</label>
      {children}
      {error && <span id={`${id}-error`} className="field__error" role="alert">{error}</span>}
    </div>
  );
}
