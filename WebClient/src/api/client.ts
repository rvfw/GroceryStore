const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5000/api/v1";

export class ApiError extends Error {
  public readonly status: number;
  public readonly details?: unknown;

  constructor(message: string, status: number, details?: unknown) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.details = details;
  }
}

type RequestMethod = "GET" | "POST" | "PATCH";

interface RequestConfig<TBody> {
  method?: RequestMethod;
  body?: TBody;
}

export async function apiRequest<TResponse, TBody = undefined>(
  path: string,
  config: RequestConfig<TBody> = {},
): Promise<TResponse> {
  const { method = "GET", body } = config;
  const response = await fetch(`${API_BASE_URL}${path}`, {
    method,
    headers: body ? { "Content-Type": "application/json" } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  });

  const isJson = response.headers.get("content-type")?.includes("application/json") ?? false;
  const payload = isJson ? await response.json() : null;

  if (!response.ok) {
    const details = payload && typeof payload === "object" ? payload : undefined;
    const errors = details && "errors" in details ? (details as { errors?: string[] }).errors : undefined;
    const message = errors?.length
      ? errors.join(", ")
      : `Ошибка запроса. Код: ${response.status}`;
    throw new ApiError(message, response.status, details);
  }

  return payload as TResponse;
}
