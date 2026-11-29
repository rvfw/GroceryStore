import { apiRequest } from "./client";
import type {
  CategoryDto,
  CreateDailyLossRequest,
  CreateDailyReceiptRequest,
  CreateDailySaleRequest,
  CreateGroupRequest,
  CreateProductRequest,
  CreateStockItemRequest,
  CreateStoreRequest,
  CreateTitleRequest,
  DailyLossDto,
  DailyReceiptDto,
  DailySaleDto,
  AutomaticOrderDto,
  GradeDto,
  GroupDto,
  Id,
  ProducerDto,
  ProductDto,
  StockItemDto,
  StockItemStatisticsDto,
  StoreDto,
  StoreReportDto,
  UpdateStockItemRequest,
  UpdateStoreRequest,
  UserDto,
  StoreMemberDto,
  StoreRole,
} from "../types";

function toQuery(params: Record<string, string | number | undefined | null>): string {
  const search = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== "") {
      search.set(key, String(value));
    }
  });
  const query = search.toString();
  return query ? `?${query}` : "";
}

export const groceryApi = {
  me: () => apiRequest<UserDto>("/auth/me"),
  register: (body: { email: string; password: string }) =>
    apiRequest<UserDto, typeof body>("/auth/register", { method: "POST", body }),
  login: (body: { email: string; password: string }) =>
    apiRequest<UserDto, typeof body>("/auth/login", { method: "POST", body }),
  logout: () => apiRequest<void>("/auth/logout", { method: "POST" }),
  getAccess: (storeId: Id) => apiRequest<{ role: StoreRole }>(`/stores/${storeId}/access`),
  getMembers: (storeId: Id) => apiRequest<StoreMemberDto[]>(`/stores/${storeId}/members`),
  assignRole: (storeId: Id, body: { email: string; role: Exclude<StoreRole, "Owner"> }) =>
    apiRequest<StoreMemberDto, typeof body>(`/stores/${storeId}/members`, { method: "POST", body }),
  removeRole: (storeId: Id, userId: Id) =>
    apiRequest<void>(`/stores/${storeId}/members/${userId}`, { method: "DELETE" }),
  transferOwner: (storeId: Id, body: { email: string }) =>
    apiRequest<void, typeof body>(`/stores/${storeId}/owner`, { method: "POST", body }),
  getProducts: (params?: { categoryId?: Id; producerId?: Id; query?: string; limit?: number }) =>
    apiRequest<ProductDto[]>(
      `/products${toQuery({
        categoryId: params?.categoryId,
        producerId: params?.producerId,
        query: params?.query,
        limit: params?.limit,
      })}`,
    ),
  createProduct: (body: CreateProductRequest) =>
    apiRequest<ProductDto, CreateProductRequest>("/products", { method: "POST", body }),
  getCategories: (params?: { query?: string; limit?: number }) =>
    apiRequest<CategoryDto[]>(`/products/categories${toQuery({ query: params?.query, limit: params?.limit })}`),
  createCategory: (body: CreateTitleRequest) =>
    apiRequest<CategoryDto, CreateTitleRequest>("/products/categories", { method: "POST", body }),
  getProducers: (params?: { query?: string; limit?: number }) =>
    apiRequest<ProducerDto[]>(`/products/producers${toQuery({ query: params?.query, limit: params?.limit })}`),
  createProducer: (body: CreateTitleRequest) =>
    apiRequest<ProducerDto, CreateTitleRequest>("/products/producers", { method: "POST", body }),
  getGrades: (params?: { query?: string; limit?: number }) =>
    apiRequest<GradeDto[]>(`/products/grades${toQuery({ query: params?.query, limit: params?.limit })}`),
  createGrade: (body: CreateTitleRequest) =>
    apiRequest<GradeDto, CreateTitleRequest>("/products/grades", { method: "POST", body }),

  createStore: (body: CreateStoreRequest) =>
    apiRequest<StoreDto, CreateStoreRequest>("/stores", { method: "POST", body }),
  getStores: () => apiRequest<StoreDto[]>("/stores"),
  getStoreById: (storeId: Id) => apiRequest<StoreDto>(`/stores/${storeId}`),
  updateStore: (storeId: Id, body: UpdateStoreRequest) =>
    apiRequest<StoreDto, UpdateStoreRequest>(`/stores/${storeId}`, { method: "PATCH", body }),
  getGroups: (storeId: Id) => apiRequest<GroupDto[]>(`/stores/${storeId}/groups`),
  createGroup: (storeId: Id, body: CreateGroupRequest) =>
    apiRequest<GroupDto, CreateGroupRequest>(`/stores/${storeId}/groups`, { method: "POST", body }),
  getInventory: (storeId: Id) => apiRequest<StockItemDto[]>(`/stores/${storeId}/inventory`),
  createStockItem: (storeId: Id, body: CreateStockItemRequest) =>
    apiRequest<StockItemDto, CreateStockItemRequest>(`/stores/${storeId}/inventory`, {
      method: "POST",
      body,
    }),
  updateStockItem: (storeId: Id, productId: Id, body: UpdateStockItemRequest) =>
    apiRequest<StockItemDto, UpdateStockItemRequest>(`/stores/${storeId}/inventory/${productId}`, {
      method: "PATCH",
      body,
    }),

  createSale: (storeId: Id, body: CreateDailySaleRequest) =>
    apiRequest<DailySaleDto, CreateDailySaleRequest>(`/stores/${storeId}/daily/sales`, {
      method: "POST",
      body,
    }),
  createLoss: (storeId: Id, body: CreateDailyLossRequest) =>
    apiRequest<DailyLossDto, CreateDailyLossRequest>(`/stores/${storeId}/daily/loss`, {
      method: "POST",
      body,
    }),
  createReceipt: (storeId: Id, body: CreateDailyReceiptRequest) =>
    apiRequest<DailyReceiptDto, CreateDailyReceiptRequest>(`/stores/${storeId}/daily/receipts`, {
      method: "POST",
      body,
    }),
  getAutomaticOrders: (
    storeId: Id,
    filters: { asOf?: string; analysisDays?: number; coverageDays?: number },
  ) =>
    apiRequest<AutomaticOrderDto[]>(
      `/stores/${storeId}/automatic-orders${toQuery({
        as_of: filters.asOf,
        analysis_days: filters.analysisDays,
        coverage_days: filters.coverageDays,
      })}`,
    ),
  writeOffExpiredStock: (storeId: Id, asOf?: string) =>
    apiRequest<DailyLossDto[]>(
      `/stores/${storeId}/daily/expired-losses${toQuery({
        as_of: asOf,
      })}`,
      { method: "POST" },
    ),
  getStatistics: (
    storeId: Id,
    filters: {
      from?: string;
      to?: string;
      productId?: Id;
      departmentId?: Id;
      categoryId?: Id;
      producerId?: Id;
    },
  ) =>
    apiRequest<StoreReportDto>(
      `/stores/${storeId}/statistics${toQuery({
        from: filters.from,
        to: filters.to,
        product_id: filters.productId,
        group_id: filters.departmentId,
        category_id: filters.categoryId,
        producer_id: filters.producerId,
      })}`,
    ),
  getTopProducts: (
    storeId: Id,
    filters: {
      from?: string;
      to?: string;
      departmentId?: Id;
      categoryId?: Id;
      producerId?: Id;
      desc?: boolean;
      count?: number;
    },
  ) =>
    apiRequest<StockItemStatisticsDto[]>(
      `/stores/${storeId}/statistics/top-products${toQuery({
        from: filters.from,
        to: filters.to,
        group_id: filters.departmentId,
        category_id: filters.categoryId,
        producer_id: filters.producerId,
        desc: filters.desc === undefined ? undefined : String(filters.desc),
        count: filters.count,
      })}`,
    ),
};
