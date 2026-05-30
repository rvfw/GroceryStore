const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ??
  (import.meta.env.DEV ? "http://localhost:5000/api/v2" : "/api/v2");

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

function normalizeApiErrorMessage(payload: unknown, status: number): string {
  if (!payload || typeof payload !== "object") {
    return `Ошибка запроса. Код: ${status}`;
  }

  const data = payload as Record<string, unknown>;

  const translateError = (message: string): string => {
    const normalized = message.trim();
    const lower = normalized.toLowerCase();
    if (!normalized) return normalized;

    if (lower.includes("insufficient stock")) return "Недостаточно товара на складе для этой операции.";
    if (lower.includes("store was not found")) return "Магазин не найден.";
    if (lower.includes("product was not found")) return "Товар не найден.";
    if (lower.includes("stock item was not found")) return "Позиция инвентаря не найдена.";
    if (lower.includes("group with this title already exists")) return "Отдел с таким названием уже существует.";
    if (lower.includes("store with this inn already exists")) return "Магазин с таким ИНН уже существует.";
    if (lower.includes("already exists")) return "Запись с таким названием уже существует.";
    if (lower.includes("must be less than or equal")) return "Дата \"С\" должна быть меньше или равна дате \"По\".";

    return normalized;
  };

  const errors = data.errors;
  if (Array.isArray(errors) && errors.length > 0) {
    const parsed = errors
      .map((item) => {
        if (typeof item === "string") return item;
        if (item && typeof item === "object") {
          const e = item as Record<string, unknown>;
          const identifier = typeof e.identifier === "string" ? e.identifier : "";
          const message =
            typeof e.errorMessage === "string"
              ? e.errorMessage
              : typeof e.error_message === "string"
                ? e.error_message
                : "";
          if (identifier && message) return `${identifier}: ${message}`;
          return message || identifier || "";
        }
        return "";
      })
      .filter(Boolean);

    if (parsed.length > 0) {
      return parsed.map(translateError).join("; ");
    }
  }

  // RFC 7807 / ASP.NET ValidationProblemDetails style:
  // { errors: { field: ["msg1", "msg2"], ... } }
  if (errors && typeof errors === "object" && !Array.isArray(errors)) {
    const dict = errors as Record<string, unknown>;
    const parsed = Object.entries(dict)
      .flatMap(([key, value]) => {
        if (Array.isArray(value)) {
          return value
            .filter((v) => typeof v === "string" && v.trim().length > 0)
            .map((msg) => `${key}: ${msg}`);
        }
        if (typeof value === "string" && value.trim()) return [`${key}: ${value}`];
        return [];
      })
      .map(translateError);
    if (parsed.length > 0) {
      // ASP.NET обычно возвращает общий title "One or more validation errors occurred.".
      // Для UX лучше показать хотя бы первую конкретную ошибку.
      return parsed[0]!;
    }
  }

  if (typeof data.detail === "string" && data.detail.trim()) {
    return translateError(data.detail);
  }

  if (typeof data.title === "string" && data.title.trim()) {
    return translateError(data.title);
  }

  return `Ошибка запроса. Код: ${status}`;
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

  const contentType = response.headers.get("content-type") ?? "";
  const isJson = contentType.toLowerCase().includes("json");
  const payload = isJson ? await response.json() : await response.text().catch(() => null);

  if (!response.ok) {
    const details = payload && typeof payload === "object" ? payload : undefined;
    const message = normalizeApiErrorMessage(payload, response.status);
    throw new ApiError(message, response.status, details);
  }

  return payload as TResponse;
}
