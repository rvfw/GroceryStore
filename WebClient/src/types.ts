export type Id = number;

export interface UserDto {
  id: Id;
  email: string;
}

export type StoreRole = "Owner" | "Admin" | "Manager" | "Accountant";

export interface StoreMemberDto {
  userId: Id;
  email: string;
  role: StoreRole;
}

export interface StoreDto {
  id: Id;
  title: string;
  address: string;
  inn: string;
  phone?: string | null;
  warehouseVolumeMl?: number | null;
}

export interface CreateStoreRequest {
  title: string;
  address: string;
  inn: string;
  phone?: string;
  warehouseVolumeMl?: number | null;
}

export interface UpdateStoreRequest {
  title?: string;
  address?: string;
  inn?: string;
  phone?: string;
  warehouseVolumeMl?: number | null;
}

export interface GroupDto {
  id: Id;
  storeId: Id;
  title: string;
}

export interface CreateGroupRequest {
  title: string;
}

export interface ProductDto {
  id: Id;
  title: string;
  imageUrl?: string | null;
  categoryId: Id;
  categoryTitle: string;
  producerId: Id;
  producerTitle: string;
  gradeId?: Id | null;
  gradeTitle?: string | null;
  weightG?: number | null;
  volumeMl?: number | null;
  shelfLifeDays?: number | null;
}

export interface CreateProductRequest {
  title: string;
  imageUrl?: string;
  categoryId: Id;
  producerId: Id;
  gradeId?: Id | null;
  weightG?: number | null;
  volumeMl?: number | null;
  shelfLifeDays?: number | null;
}

export interface CategoryDto {
  id: Id;
  title: string;
}

export interface ProducerDto {
  id: Id;
  title: string;
}

export interface GradeDto {
  id: Id;
  title: string;
}

export interface CreateTitleRequest {
  title: string;
}

export interface StockItemDto {
  id: Id;
  storeId: Id;
  product: ProductDto;
  cost: number;
  count: number;
  groupId?: Id | null;
  groupTitle?: string | null;
}

export interface CreateStockItemRequest {
  productId: Id;
  cost: number;
  count: number;
  groupId?: Id | null;
}

export interface UpdateStockItemRequest {
  cost?: number | null;
  groupId?: Id | null;
}

export interface DailySaleDto {
  id: Id;
  storeId: Id;
  groupId?: Id | null;
  groupTitle?: string | null;
  product: ProductDto;
  date: string;
  quantity: number;
  unitCost: number;
  unitPrice: number;
}

export interface CreateDailySaleRequest {
  productId: Id;
  groupId?: Id | null;
  date: string;
  quantity: number;
  unitPrice: number;
}

export interface DailyLossDto {
  id: Id;
  storeId: Id;
  groupId?: Id | null;
  groupTitle?: string | null;
  product: ProductDto;
  date: string;
  quantity: number;
  unitCost: number;
}

export interface CreateDailyLossRequest {
  productId: Id;
  groupId?: Id | null;
  date: string;
  quantity: number;
}

export interface DailyReceiptDto {
  id: Id;
  storeId: Id;
  groupId?: Id | null;
  groupTitle?: string | null;
  product: ProductDto;
  date: string;
  quantity: number;
  cost: number;
}

export interface CreateDailyReceiptRequest {
  productId: Id;
  groupId?: Id | null;
  date: string;
  quantity: number;
  cost: number;
}

export interface StoreStatisticsDto {
  soldQuantity: number;
  salesRevenue: number;
  salesCost: number;
  salesProfit: number;
  lostQuantity: number;
  lossCost: number;
  receiptQuantity: number;
  receiptsCost: number;
}

export interface StoreReportDto {
  storeId: Id;
  from: string;
  to: string;
  productId?: Id | null;
  departmentId?: Id | null;
  categoryId?: Id | null;
  producerId?: Id | null;
  currentStockQuantity: number;
  currentStockCost: number;
  statistics: StoreStatisticsDto;
  sales: DailySaleDto[];
  losses: DailyLossDto[];
  receipts: DailyReceiptDto[];
}

export interface StockItemStatisticsDto {
  id: Id;
  storeId: Id;
  sumCost: number;
  income: number;
  count: number;
  groupId?: Id | null;
  groupTitle?: string | null;
}

export interface AutomaticOrderDto {
  storeId: Id;
  product: ProductDto;
  groupId?: Id | null;
  groupTitle?: string | null;
  currentQuantity: number;
  targetQuantity: number;
  suggestedQuantity: number;
  averageDailySales: number;
  shelfLifeDays?: number | null;
  unitVolumeMl: number;
  plannedVolumeMl: number;
}
