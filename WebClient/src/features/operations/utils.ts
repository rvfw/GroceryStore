import type { StoreReportDto } from "../../types";

export interface DailyStatisticsRow {
  date: string;
  soldQuantity: number;
  salesRevenue: number;
  salesCost: number;
  lossQuantity: number;
  lossCost: number;
  receiptQuantity: number;
  receiptCost: number;
}

interface StockDailyRow {
  date: string;
  stockQuantity: number;
  stockCost: number;
}

export interface DailyChartRow {
  date: string;
  salesQuantity: number;
  salesAmount: number;
  salesProfit: number;
  lossQuantity: number;
  lossAmount: number;
  receiptQuantity: number;
  receiptAmount: number;
  stockQuantity: number;
  stockAmount: number;
}

export const TABLE_PAGE_SIZE = 10;
export const TABLE_ROW_HEIGHT_PX = 33;
export const DICTIONARY_LIMIT = 500;
export const AUTOCOMPLETE_LIMIT = 10;

export function today(): string {
  const now = new Date();
  now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
  return now.toISOString().slice(0, 10);
}

export function formatMoney(value: number): string {
  return new Intl.NumberFormat("ru-RU", {
    style: "currency",
    currency: "RUB",
    maximumFractionDigits: 2,
  }).format(value);
}

export function formatShortDate(isoDate: string): string {
  const [year, month, day] = isoDate.split("-");
  if (!year || !month || !day) return isoDate;
  return `${day}.${month}`;
}

function buildDailyStatistics(report: StoreReportDto): DailyStatisticsRow[] {
  const byDate = new Map<string, DailyStatisticsRow>();

  const getOrCreate = (date: string): DailyStatisticsRow => {
    const row = byDate.get(date);
    if (row) return row;
    const created: DailyStatisticsRow = {
      date,
      soldQuantity: 0,
      salesRevenue: 0,
      salesCost: 0,
      lossQuantity: 0,
      lossCost: 0,
      receiptQuantity: 0,
      receiptCost: 0,
    };
    byDate.set(date, created);
    return created;
  };

  for (const sale of report.sales) {
    const row = getOrCreate(sale.date);
    row.soldQuantity += sale.quantity;
    row.salesRevenue += sale.quantity * sale.unitPrice;
    row.salesCost += sale.quantity * sale.unitCost;
  }

  for (const loss of report.losses) {
    const row = getOrCreate(loss.date);
    row.lossQuantity += loss.quantity;
    row.lossCost += loss.quantity * loss.unitCost;
  }

  for (const receipt of report.receipts) {
    const row = getOrCreate(receipt.date);
    row.receiptQuantity += receipt.quantity;
    row.receiptCost += receipt.cost;
  }

  return [...byDate.values()].sort((a, b) => a.date.localeCompare(b.date));
}

function listDates(from: string, to: string): string[] {
  if (!from || !to || from > to) return [];

  const parseIsoDate = (value: string): Date => {
    const [year, month, day] = value.split("-").map(Number);
    return new Date(Date.UTC(year, month - 1, day));
  };

  const toIsoDate = (value: Date): string => {
    const year = value.getUTCFullYear();
    const month = String(value.getUTCMonth() + 1).padStart(2, "0");
    const day = String(value.getUTCDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
  };

  const dates: string[] = [];
  let cursor = parseIsoDate(from);
  const end = parseIsoDate(to);

  while (cursor <= end) {
    dates.push(toIsoDate(cursor));
    cursor = new Date(Date.UTC(cursor.getUTCFullYear(), cursor.getUTCMonth(), cursor.getUTCDate() + 1));
  }

  return dates;
}

function buildStockSeries(report: StoreReportDto, byDate: Map<string, DailyStatisticsRow>): StockDailyRow[] {
  const dates = listDates(report.from, report.to);
  if (dates.length === 0) return [];

  let stockQuantity =
    report.currentStockQuantity - report.statistics.receiptQuantity + report.statistics.soldQuantity + report.statistics.lostQuantity;
  let stockCost =
    report.currentStockCost - report.statistics.receiptsCost + report.statistics.salesCost + report.statistics.lossCost;

  return dates.map((date) => {
    const day = byDate.get(date);
    if (day) {
      stockQuantity += day.receiptQuantity - day.soldQuantity - day.lossQuantity;
      stockCost += day.receiptCost - day.salesCost - day.lossCost;
    }

    return {
      date,
      stockQuantity,
      stockCost,
    };
  });
}

export function buildChartRows(report: StoreReportDto): DailyChartRow[] {
  const dailyRows = buildDailyStatistics(report);
  const byDate = new Map(dailyRows.map((row) => [row.date, row] as const));
  const stockRows = buildStockSeries(report, byDate);

  return stockRows.map((stock) => {
    const day = byDate.get(stock.date);
    return {
      date: stock.date,
      salesQuantity: day?.soldQuantity ?? 0,
      salesAmount: day?.salesRevenue ?? 0,
      salesProfit: (day?.salesRevenue ?? 0) - (day?.salesCost ?? 0),
      lossQuantity: day?.lossQuantity ?? 0,
      lossAmount: day?.lossCost ?? 0,
      receiptQuantity: day?.receiptQuantity ?? 0,
      receiptAmount: day?.receiptCost ?? 0,
      stockQuantity: stock.stockQuantity,
      stockAmount: stock.stockCost,
    };
  });
}
