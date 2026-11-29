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

type RequestMethod = "GET" | "POST" | "PATCH" | "DELETE";

interface RequestConfig<TBody> {
  method?: RequestMethod;
  body?: TBody;
}

const fieldNames: Record<string, string> = {
  email: "Почта",
  password: "Пароль",
  title: "Название",
  address: "Адрес",
  inn: "ИНН",
  phone: "Телефон",
  warehousevolumeml: "Объём склада",
  productid: "Товар",
  categoryid: "Категория",
  producerid: "Производитель",
  gradeid: "Сорт",
  groupid: "Отдел",
  cost: "Себестоимость",
  count: "Количество",
  quantity: "Количество",
  unitprice: "Цена",
  date: "Дата",
  analysisdays: "Период анализа",
  coveragedays: "Период покрытия",
  shelflifedays: "Срок годности",
  role: "Роль",
};

function statusMessage(status: number): string {
  if (status === 400 || status === 422) return "Проверьте введённые данные и попробуйте снова.";
  if (status === 401) return "Войдите в аккаунт, чтобы продолжить.";
  if (status === 403) return "У вас нет прав для этого действия.";
  if (status === 404) return "Запрашиваемые данные не найдены.";
  if (status === 408 || status === 504) return "Сервер не ответил вовремя. Попробуйте ещё раз.";
  if (status === 409) return "Такая запись уже существует или данные были изменены.";
  if (status === 429) return "Слишком много попыток. Подождите минуту и попробуйте снова.";
  if (status >= 500) return "Ошибка сервера. Попробуйте позже.";
  return "Не удалось выполнить запрос. Попробуйте ещё раз.";
}

function translateError(message: string, field?: string): string | null {
  const normalized = message.trim();
  const lower = normalized.toLowerCase();
  const fieldName = fieldNames[field?.toLowerCase() ?? ""] ?? "Поле";
  if (!normalized) return null;

  if (lower.includes("invalid email or password")) return "Неверная почта или пароль.";
  if (lower.includes("email is already registered")) return "Эта почта уже зарегистрирована.";
  if (lower.includes("user must register first")) return "Сотрудник должен сначала зарегистрироваться.";
  if (lower.includes("owner role cannot be changed")) return "Роль владельца нельзя изменить через назначение сотрудников.";
  if (lower.includes("already the owner")) return "Этот пользователь уже владелец магазина.";
  if (lower.includes("invalid role")) return "Выберите допустимую роль.";
  if (lower.includes("insufficient stock")) return "Недостаточно товара на складе для этой операции.";
  if (lower.includes("store was not found")) return "Магазин не найден.";
  if (lower.includes("stock item was not found")) return "Позиция инвентаря не найдена.";
  if (lower.includes("product was not found")) return "Товар не найден.";
  if (lower.includes("category was not found")) return "Категория не найдена.";
  if (lower.includes("producer was not found")) return "Производитель не найден.";
  if (lower.includes("grade was not found")) return "Сорт не найден.";
  if (lower.includes("group with this title already exists")) return "Отдел с таким названием уже существует.";
  if (lower.includes("store with this inn already exists")) return "Магазин с таким ИНН уже существует.";
  if (lower.includes("stock item already exists")) return "Этот товар уже добавлен в инвентарь магазина.";
  if (lower.includes("already exists")) return "Запись с таким названием уже существует.";
  if (lower.includes("must be less than or equal")) return "Дата «С» должна быть не позже даты «По».";
  if (lower.includes("analysisdays") && lower.includes("greater than zero")) return "Период анализа должен быть больше нуля.";
  if (lower.includes("coveragedays") && lower.includes("greater than zero")) return "Период покрытия должен быть больше нуля.";
  if (lower.includes("valid e-mail address")) return "Введите корректный адрес почты.";
  if (lower.includes("is required")) return `${fieldName}: заполните поле.`;

  const minimumLength = lower.match(/minimum length of ['\"]?(\d+)/);
  if (minimumLength) return `${fieldName}: минимум ${minimumLength[1]} символов.`;
  const maximumLength = lower.match(/maximum length of ['\"]?(\d+)/);
  if (maximumLength) return `${fieldName}: максимум ${maximumLength[1]} символов.`;
  if (lower.includes("must be between")) return `${fieldName}: значение вне допустимого диапазона.`;
  if (lower.includes("could not be converted")) return `${fieldName}: неверный формат значения.`;
  if (/[А-Яа-яЁё]/.test(normalized)) return normalized;
  return null;
}

function normalizeApiErrorMessage(payload: unknown, status: number): string {
  if (status >= 500) return statusMessage(status);

  const messages: string[] = [];
  if (payload && typeof payload === "object") {
    const data = payload as Record<string, unknown>;
    if (Array.isArray(data.errors)) {
      for (const item of data.errors) {
        if (typeof item === "string") {
          const translated = translateError(item);
          if (translated) messages.push(translated);
        } else if (item && typeof item === "object") {
          const error = item as Record<string, unknown>;
          const message = error.errorMessage ?? error.error_message;
          if (typeof message === "string") {
            const translated = translateError(message, typeof error.identifier === "string" ? error.identifier : undefined);
            if (translated) messages.push(translated);
          }
        }
      }
    } else if (data.errors && typeof data.errors === "object") {
      for (const [field, value] of Object.entries(data.errors)) {
        const fieldMessages = Array.isArray(value) ? value : [value];
        for (const message of fieldMessages) {
          if (typeof message === "string") {
            const translated = translateError(message, field);
            if (translated) messages.push(translated);
          }
        }
      }
    }

    for (const value of [data.error, data.detail, data.title]) {
      if (typeof value === "string") {
        const translated = translateError(value);
        if (translated) messages.push(translated);
      }
    }
  } else if (typeof payload === "string") {
    const translated = translateError(payload);
    if (translated) messages.push(translated);
  }

  return [...new Set(messages)].slice(0, 3).join(" ") || statusMessage(status);
}

export async function apiRequest<TResponse, TBody = undefined>(
  path: string,
  config: RequestConfig<TBody> = {},
): Promise<TResponse> {
  const { method = "GET", body } = config;
  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      method,
      credentials: "include",
      headers: body ? { "Content-Type": "application/json" } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    });
  } catch {
    throw new ApiError("Не удалось связаться с сервером. Проверьте соединение и попробуйте снова.", 0);
  }

  const contentType = response.headers.get("content-type") ?? "";
  const isJson = contentType.toLowerCase().includes("json");
  const raw = await response.text().catch(() => "");
  let payload: unknown = raw || null;
  if (isJson && raw) {
    try {
      payload = JSON.parse(raw);
    } catch {
      payload = null;
    }
  }

  if (!response.ok) {
    const details = payload && typeof payload === "object" ? payload : undefined;
    const message = normalizeApiErrorMessage(payload, response.status);
    throw new ApiError(message, response.status, details);
  }

  return payload as TResponse;
}
