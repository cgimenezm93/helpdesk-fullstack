const USER = import.meta.env.VITE_USER ?? "ana@empresa.cl";

export interface ProblemDetails {
  status?: number;
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  status: number;
  fieldErrors?: Record<string, string[]>;

  constructor(status: number, message: string, fieldErrors?: Record<string, string[]>) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.fieldErrors = fieldErrors;
  }

  get friendly(): string {
    switch (this.status) {
      case 0: return "No se pudo conectar con el servidor. Esta el backend corriendo?";
      case 400: return "Hay datos invalidos en el formulario.";
      case 401: return "No autenticado. Falta la identidad del usuario.";
      case 404: return "El recurso solicitado no existe.";
      case 409: return this.message || "La operacion entra en conflicto con el estado actual.";
      case 500: return "Error interno del servidor. Intenta nuevamente.";
      default: return this.message || "Ocurrio un error inesperado.";
    }
  }
}

interface RequestOptions {
  method?: string;
  body?: unknown;
  signal?: AbortSignal;
}

export async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  let res: Response;
  try {
    res = await fetch(`/api${path}`, {
      method: options.method ?? "GET",
      headers: { "Content-Type": "application/json", "X-User": USER },
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
      signal: options.signal,
    });
  } catch (e) {
    if ((e as Error).name === "AbortError") throw e;
    throw new ApiError(0, "Fallo de red");
  }

  if (!res.ok) {
    const problem = await safeJson<ProblemDetails>(res);
    throw new ApiError(res.status, problem?.detail ?? problem?.title ?? res.statusText, problem?.errors);
  }

  if (res.status === 204) return undefined as T;
  return (await res.json()) as T;
}

async function safeJson<T>(res: Response): Promise<T | undefined> {
  try { return (await res.json()) as T; } catch { return undefined; }
}
