import { useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Divider,
  Grid,
  IconButton,
  MenuItem,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from "@mui/material";
import { LineChart } from "@mui/x-charts/LineChart";
import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import ArrowForwardIosIcon from "@mui/icons-material/ArrowForwardIos";
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { ProductDto, StoreReportDto } from "../../types";

interface OperationsViewProps {
  activeStoreId: number | null;
  activeStoreTitle: string | null;
  products: ProductDto[];
}

function today(): string {
  const now = new Date();
  now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
  return now.toISOString().slice(0, 10);
}

interface DailyStatisticsRow {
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

interface DailyChartRow {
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

const TABLE_PAGE_SIZE = 10;
const TABLE_ROW_HEIGHT_PX = 33;

function formatMoney(value: number): string {
  return new Intl.NumberFormat("ru-RU", {
    style: "currency",
    currency: "RUB",
    maximumFractionDigits: 2,
  }).format(value);
}

function formatShortDate(isoDate: string): string {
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

function buildChartRows(report: StoreReportDto): DailyChartRow[] {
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

export function OperationsView({ activeStoreId, activeStoreTitle, products }: OperationsViewProps) {
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [report, setReport] = useState<StoreReportDto | null>(null);
  const [hoveredDate, setHoveredDate] = useState<string | null>(null);
  const [tablePage, setTablePage] = useState(0);

  const [saleForm, setSaleForm] = useState({ productId: "", date: today(), quantity: "1", unitPrice: "0" });
  const [lossForm, setLossForm] = useState({ productId: "", date: today(), quantity: "1" });
  const [receiptForm, setReceiptForm] = useState({ productId: "", date: today(), quantity: "1", cost: "0" });
  const [statisticsForm, setStatisticsForm] = useState({
    from: "",
    to: "",
    productId: "",
    departmentId: "",
    categoryId: "",
    producerId: "",
  });

  const selectedStoreId = useMemo(() => activeStoreId, [activeStoreId]);
  const disabled = selectedStoreId === null;
  const chartRows = useMemo(() => (report ? buildChartRows(report) : []), [report]);
  const tableRowsDesc = useMemo(() => [...chartRows].reverse(), [chartRows]);
  const totalTablePages = useMemo(
    () => Math.ceil(tableRowsDesc.length / TABLE_PAGE_SIZE),
    [tableRowsDesc.length],
  );
  const pagedTableRows = useMemo(() => {
    const start = tablePage * TABLE_PAGE_SIZE;
    return tableRowsDesc.slice(start, start + TABLE_PAGE_SIZE);
  }, [tablePage, tableRowsDesc]);
  const chartDates = useMemo(() => chartRows.map((row) => row.date), [chartRows]);
  const highlightedAxis = useMemo(() => {
    if (!hoveredDate) return [];
    const dataIndex = chartDates.findIndex((date) => date === hoveredDate);
    if (dataIndex < 0) return [];
    return [{ axisId: "x", dataIndex }];
  }, [chartDates, hoveredDate]);
  const missingRowsCount = useMemo(
    () => Math.max(0, TABLE_PAGE_SIZE - pagedTableRows.length),
    [pagedTableRows.length],
  );
  const hasMatchedData = useMemo(() => {
    if (!report) return false;
    return (
      report.currentStockQuantity > 0 ||
      report.statistics.soldQuantity > 0 ||
      report.statistics.lostQuantity > 0 ||
      report.statistics.receiptQuantity > 0
    );
  }, [report]);

  const withStoreValidation = <T,>(fn: (id: number) => Promise<T>) => {
    if (!selectedStoreId) {
      setError("Сначала выберите магазин.");
      return null;
    }
    return fn(selectedStoreId);
  };

  const handleCreateSale = async () => {
    setError(null);
    setSuccess(null);
    if (!saleForm.productId) {
      setError("Выберите товар для продажи.");
      return;
    }
    const result = withStoreValidation((id) =>
      groceryApi.createSale(id, {
        productId: Number(saleForm.productId),
        date: saleForm.date,
        quantity: Number(saleForm.quantity),
        unitPrice: Number(saleForm.unitPrice),
      }),
    );
    if (!result) return;
    try {
      await result;
      setSuccess("Продажа успешно зарегистрирована.");
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось зарегистрировать продажу.");
    }
  };

  const handleCreateLoss = async () => {
    setError(null);
    setSuccess(null);
    if (!lossForm.productId) {
      setError("Выберите товар для списания.");
      return;
    }
    const result = withStoreValidation((id) =>
      groceryApi.createLoss(id, {
        productId: Number(lossForm.productId),
        date: lossForm.date,
        quantity: Number(lossForm.quantity),
      }),
    );
    if (!result) return;
    try {
      await result;
      setSuccess("Списание успешно зарегистрировано.");
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось зарегистрировать списание.");
    }
  };

  const handleCreateReceipt = async () => {
    setError(null);
    setSuccess(null);
    if (!receiptForm.productId) {
      setError("Выберите товар для поступления.");
      return;
    }
    const result = withStoreValidation((id) =>
      groceryApi.createReceipt(id, {
        productId: Number(receiptForm.productId),
        date: receiptForm.date,
        quantity: Number(receiptForm.quantity),
        cost: Number(receiptForm.cost),
      }),
    );
    if (!result) return;
    try {
      await result;
      setSuccess("Поступление успешно зарегистрировано.");
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось зарегистрировать поступление.");
    }
  };

  const handleLoadStatistics = async () => {
    setError(null);
    setSuccess(null);
    const result = withStoreValidation((id) =>
      groceryApi.getStatistics(id, {
        from: statisticsForm.from || undefined,
        to: statisticsForm.to || undefined,
        productId: statisticsForm.productId ? Number(statisticsForm.productId) : undefined,
        departmentId: statisticsForm.departmentId ? Number(statisticsForm.departmentId) : undefined,
        categoryId: statisticsForm.categoryId ? Number(statisticsForm.categoryId) : undefined,
        producerId: statisticsForm.producerId ? Number(statisticsForm.producerId) : undefined,
      }),
    );
    if (!result) return;
    try {
      const response = await result;
      setReport(response);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить статистику.");
    }
  };

  const handleChartHoverChange = (axisItems: Array<{ axisId: string | number; dataIndex: number }>) => {
    const axisItem = axisItems.find((item) => item.axisId === "x");
    if (!axisItem) {
      setHoveredDate(null);
      return;
    }
    const date = chartDates[axisItem.dataIndex];
    setHoveredDate(date ?? null);
    if (date) {
      const rowIndex = tableRowsDesc.findIndex((row) => row.date === date);
      if (rowIndex >= 0) {
        const nextPage = Math.floor(rowIndex / TABLE_PAGE_SIZE);
        setTablePage((prev) => (prev === nextPage ? prev : nextPage));
      }
    }
  };

  useEffect(() => {
    setTablePage(0);
  }, [report]);

  useEffect(() => {
    if (totalTablePages === 0 && tablePage !== 0) {
      setTablePage(0);
      return;
    }
    if (totalTablePages > 0 && tablePage > totalTablePages - 1) {
      setTablePage(totalTablePages - 1);
    }
  }, [tablePage, totalTablePages]);

  return (
    <Stack spacing={2}>
      <Typography variant="h5">Операции</Typography>
      <Typography variant="body1">
        Активный магазин:{" "}
        {selectedStoreId
          ? `#${selectedStoreId}${activeStoreTitle ? ` "${activeStoreTitle}"` : ""}`
          : "не выбран"}
      </Typography>

      {error && <Alert severity="error">{error}</Alert>}
      {success && <Alert severity="success">{success}</Alert>}
      {disabled && (
        <Alert severity="info">Сначала выберите магазин. Операции и статистика без него недоступны.</Alert>
      )}

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Продажа за день</Typography>
                <TextField
                  size="small"
                  select
                  label="Товар"
                  value={saleForm.productId}
                  disabled={disabled}
                  onChange={(event) => setSaleForm((prev) => ({ ...prev, productId: event.target.value }))}
                >
                  {products.map((product) => (
                    <MenuItem key={product.id} value={String(product.id)}>
                      #{product.id} {product.title}
                    </MenuItem>
                  ))}
                </TextField>
                <TextField
                  size="small"
                  type="date"
                  label="Дата"
                  slotProps={{ inputLabel: { shrink: true } }}
                  disabled={disabled}
                  value={saleForm.date}
                  onChange={(event) => setSaleForm((prev) => ({ ...prev, date: event.target.value }))}
                />
                <TextField
                  size="small"
                  type="number"
                  label="Количество"
                  disabled={disabled}
                  value={saleForm.quantity}
                  onChange={(event) => setSaleForm((prev) => ({ ...prev, quantity: event.target.value }))}
                />
                <TextField
                  size="small"
                  type="number"
                  label="Цена продажи за единицу"
                  disabled={disabled}
                  value={saleForm.unitPrice}
                  onChange={(event) => setSaleForm((prev) => ({ ...prev, unitPrice: event.target.value }))}
                />
                <Button variant="contained" onClick={handleCreateSale} disabled={disabled}>
                  Зарегистрировать продажу
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Списание за день</Typography>
                <TextField
                  size="small"
                  select
                  label="Товар"
                  value={lossForm.productId}
                  disabled={disabled}
                  onChange={(event) => setLossForm((prev) => ({ ...prev, productId: event.target.value }))}
                >
                  {products.map((product) => (
                    <MenuItem key={product.id} value={String(product.id)}>
                      #{product.id} {product.title}
                    </MenuItem>
                  ))}
                </TextField>
                <TextField
                  size="small"
                  type="date"
                  label="Дата"
                  slotProps={{ inputLabel: { shrink: true } }}
                  disabled={disabled}
                  value={lossForm.date}
                  onChange={(event) => setLossForm((prev) => ({ ...prev, date: event.target.value }))}
                />
                <TextField
                  size="small"
                  type="number"
                  label="Количество"
                  disabled={disabled}
                  value={lossForm.quantity}
                  onChange={(event) => setLossForm((prev) => ({ ...prev, quantity: event.target.value }))}
                />
                <Button variant="contained" onClick={handleCreateLoss} disabled={disabled}>
                  Зарегистрировать списание
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Поступление за день</Typography>
                <TextField
                  size="small"
                  select
                  label="Товар"
                  value={receiptForm.productId}
                  disabled={disabled}
                  onChange={(event) => setReceiptForm((prev) => ({ ...prev, productId: event.target.value }))}
                >
                  {products.map((product) => (
                    <MenuItem key={product.id} value={String(product.id)}>
                      #{product.id} {product.title}
                    </MenuItem>
                  ))}
                </TextField>
                <TextField
                  size="small"
                  type="date"
                  label="Дата"
                  slotProps={{ inputLabel: { shrink: true } }}
                  disabled={disabled}
                  value={receiptForm.date}
                  onChange={(event) => setReceiptForm((prev) => ({ ...prev, date: event.target.value }))}
                />
                <TextField
                  size="small"
                  type="number"
                  label="Количество"
                  disabled={disabled}
                  value={receiptForm.quantity}
                  onChange={(event) => setReceiptForm((prev) => ({ ...prev, quantity: event.target.value }))}
                />
                <TextField
                  size="small"
                  type="number"
                  label="Общая стоимость"
                  disabled={disabled}
                  value={receiptForm.cost}
                  onChange={(event) => setReceiptForm((prev) => ({ ...prev, cost: event.target.value }))}
                />
                <Button variant="contained" onClick={handleCreateReceipt} disabled={disabled}>
                  Зарегистрировать поступление
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card>
        <CardContent>
          <Stack spacing={1.5}>
            <Typography variant="h6">Статистика</Typography>
            <Grid container spacing={1}>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField
                  size="small"
                  type="date"
                  fullWidth
                  label="С"
                  slotProps={{ inputLabel: { shrink: true } }}
                  disabled={disabled}
                  value={statisticsForm.from}
                  onChange={(event) => setStatisticsForm((prev) => ({ ...prev, from: event.target.value }))}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField
                  size="small"
                  type="date"
                  fullWidth
                  label="По"
                  slotProps={{ inputLabel: { shrink: true } }}
                  disabled={disabled}
                  value={statisticsForm.to}
                  onChange={(event) => setStatisticsForm((prev) => ({ ...prev, to: event.target.value }))}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField
                  size="small"
                  type="number"
                  fullWidth
                  label="ID товара"
                  disabled={disabled}
                  value={statisticsForm.productId}
                  onChange={(event) => setStatisticsForm((prev) => ({ ...prev, productId: event.target.value }))}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField
                  size="small"
                  type="number"
                  fullWidth
                  label="ID отдела"
                  disabled={disabled}
                  value={statisticsForm.departmentId}
                  onChange={(event) => setStatisticsForm((prev) => ({ ...prev, departmentId: event.target.value }))}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField
                  size="small"
                  type="number"
                  fullWidth
                  label="ID категории"
                  disabled={disabled}
                  value={statisticsForm.categoryId}
                  onChange={(event) => setStatisticsForm((prev) => ({ ...prev, categoryId: event.target.value }))}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField
                  size="small"
                  type="number"
                  fullWidth
                  label="ID производителя"
                  disabled={disabled}
                  value={statisticsForm.producerId}
                  onChange={(event) => setStatisticsForm((prev) => ({ ...prev, producerId: event.target.value }))}
                />
              </Grid>
            </Grid>
            <Button variant="outlined" onClick={handleLoadStatistics} disabled={disabled}>
              Загрузить статистику
            </Button>

            {report && (
              <Stack spacing={2}>
                <Divider />
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 3 }}>
                    <Card variant="outlined">
                      <CardContent>
                        <Typography variant="body2" color="text.secondary">
                          Прибыль
                        </Typography>
                        <Typography variant="h6">{formatMoney(report.statistics.salesProfit)}</Typography>
                      </CardContent>
                    </Card>
                  </Grid>
                  <Grid size={{ xs: 12, md: 3 }}>
                    <Card variant="outlined">
                      <CardContent>
                        <Typography variant="body2" color="text.secondary">
                          Выручка
                        </Typography>
                        <Typography variant="h6">{formatMoney(report.statistics.salesRevenue)}</Typography>
                      </CardContent>
                    </Card>
                  </Grid>
                  <Grid size={{ xs: 12, md: 3 }}>
                    <Card variant="outlined">
                      <CardContent>
                        <Typography variant="body2" color="text.secondary">
                          Продано / Списано
                        </Typography>
                        <Typography variant="h6">
                          {report.statistics.soldQuantity} / {report.statistics.lostQuantity}
                        </Typography>
                      </CardContent>
                    </Card>
                  </Grid>
                  <Grid size={{ xs: 12, md: 3 }}>
                    <Card variant="outlined">
                      <CardContent>
                        <Typography variant="body2" color="text.secondary">
                          Остаток на складе
                        </Typography>
                        <Typography variant="h6">{report.currentStockQuantity}</Typography>
                      </CardContent>
                    </Card>
                  </Grid>
                </Grid>

                <Typography variant="body2" color="text.secondary">
                  Период: {report.from} - {report.to}. Операций: продаж {report.sales.length}, списаний{" "}
                  {report.losses.length}, поступлений {report.receipts.length}.
                </Typography>

                {hasMatchedData && chartRows.length > 0 && (
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 6 }}>
                      <Card variant="outlined">
                        <CardContent>
                          <Typography variant="subtitle2" sx={{ mb: 1 }}>
                            Продажи по дням
                          </Typography>
                          <LineChart
                            height={260}
                            axisHighlight={{ x: "line", y: "none" }}
                            highlightedAxis={highlightedAxis}
                            onHighlightedAxisChange={handleChartHoverChange}
                            xAxis={[
                              {
                                id: "x",
                                scaleType: "point",
                                data: chartRows.map((row) => row.date),
                                valueFormatter: formatShortDate,
                              },
                            ]}
                            yAxis={[
                              { id: "quantity", label: "Количество" },
                              { id: "amount", label: "Сумма, ₽", position: "right" },
                            ]}
                            series={[
                              { data: chartRows.map((row) => row.salesQuantity), label: "Количество", yAxisId: "quantity" },
                              { data: chartRows.map((row) => row.salesAmount), label: "Сумма (₽)", yAxisId: "amount" },
                            ]}
                            margin={{ left: 40, right: 20, top: 20, bottom: 30 }}
                          />
                        </CardContent>
                      </Card>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                      <Card variant="outlined">
                        <CardContent>
                          <Typography variant="subtitle2" sx={{ mb: 1 }}>
                            Списания по дням
                          </Typography>
                          <LineChart
                            height={260}
                            axisHighlight={{ x: "line", y: "none" }}
                            highlightedAxis={highlightedAxis}
                            onHighlightedAxisChange={handleChartHoverChange}
                            xAxis={[
                              {
                                id: "x",
                                scaleType: "point",
                                data: chartRows.map((row) => row.date),
                                valueFormatter: formatShortDate,
                              },
                            ]}
                            yAxis={[
                              { id: "quantity", label: "Количество" },
                              { id: "amount", label: "Сумма, ₽", position: "right" },
                            ]}
                            series={[
                              { data: chartRows.map((row) => row.lossQuantity), label: "Количество", yAxisId: "quantity" },
                              { data: chartRows.map((row) => row.lossAmount), label: "Сумма (₽)", yAxisId: "amount" },
                            ]}
                            margin={{ left: 40, right: 20, top: 20, bottom: 30 }}
                          />
                        </CardContent>
                      </Card>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                      <Card variant="outlined">
                        <CardContent>
                          <Typography variant="subtitle2" sx={{ mb: 1 }}>
                            Поступления по дням
                          </Typography>
                          <LineChart
                            height={260}
                            axisHighlight={{ x: "line", y: "none" }}
                            highlightedAxis={highlightedAxis}
                            onHighlightedAxisChange={handleChartHoverChange}
                            xAxis={[
                              {
                                id: "x",
                                scaleType: "point",
                                data: chartRows.map((row) => row.date),
                                valueFormatter: formatShortDate,
                              },
                            ]}
                            yAxis={[
                              { id: "quantity", label: "Количество" },
                              { id: "amount", label: "Сумма, ₽", position: "right" },
                            ]}
                            series={[
                              { data: chartRows.map((row) => row.receiptQuantity), label: "Количество", yAxisId: "quantity" },
                              { data: chartRows.map((row) => row.receiptAmount), label: "Сумма (₽)", yAxisId: "amount" },
                            ]}
                            margin={{ left: 40, right: 20, top: 20, bottom: 30 }}
                          />
                        </CardContent>
                      </Card>
                    </Grid>
                    <Grid size={{ xs: 12, md: 6 }}>
                      <Card variant="outlined">
                        <CardContent>
                          <Typography variant="subtitle2" sx={{ mb: 1 }}>
                            Остаток по дням
                          </Typography>
                          <LineChart
                            height={260}
                            axisHighlight={{ x: "line", y: "none" }}
                            highlightedAxis={highlightedAxis}
                            onHighlightedAxisChange={handleChartHoverChange}
                            xAxis={[
                              {
                                id: "x",
                                scaleType: "point",
                                data: chartRows.map((row) => row.date),
                                valueFormatter: formatShortDate,
                              },
                            ]}
                            yAxis={[
                              { id: "quantity", label: "Количество" },
                              { id: "amount", label: "Сумма, ₽", position: "right" },
                            ]}
                            series={[
                              { data: chartRows.map((row) => row.stockQuantity), label: "Количество", yAxisId: "quantity" },
                              { data: chartRows.map((row) => row.stockAmount), label: "Сумма (₽)", yAxisId: "amount" },
                            ]}
                            margin={{ left: 40, right: 20, top: 20, bottom: 30 }}
                          />
                        </CardContent>
                      </Card>
                    </Grid>
                  </Grid>
                )}

                {hasMatchedData && pagedTableRows.length > 0 ? (
                  <Stack spacing={1}>
                    {totalTablePages > 1 && (
                      <Stack direction="row" spacing={1} alignItems="center">
                        <IconButton
                          size="small"
                          onClick={() => setTablePage((prev) => Math.max(prev - 1, 0))}
                          disabled={tablePage === 0}
                          aria-label="Предыдущая страница"
                        >
                          <ArrowBackIosNewIcon fontSize="small" />
                        </IconButton>
                        <IconButton
                          size="small"
                          onClick={() => setTablePage((prev) => Math.min(prev + 1, totalTablePages - 1))}
                          disabled={tablePage >= totalTablePages - 1}
                          aria-label="Следующая страница"
                        >
                          <ArrowForwardIosIcon fontSize="small" />
                        </IconButton>
                        <Typography variant="body2" color="text.secondary">
                          Страница {tablePage + 1} из {totalTablePages}
                        </Typography>
                      </Stack>
                    )}

                  <Table size="small">
                    <TableHead>
                      <TableRow>
                        <TableCell>Дата</TableCell>
                        <TableCell>Продажи (кол-во)</TableCell>
                        <TableCell>Продажи (сумма)</TableCell>
                        <TableCell>Списания (кол-во)</TableCell>
                        <TableCell>Списания (сумма)</TableCell>
                        <TableCell>Поступления (кол-во)</TableCell>
                        <TableCell>Поступления (сумма)</TableCell>
                        <TableCell>Остаток (кол-во)</TableCell>
                        <TableCell>Остаток (сумма)</TableCell>
                        <TableCell>Прибыль</TableCell>
                      </TableRow>
                    </TableHead>
                    <TableBody>
                      {pagedTableRows.map((day) => (
                        <TableRow
                          key={day.date}
                          hover
                          onMouseEnter={() => setHoveredDate(day.date)}
                          onMouseLeave={() => setHoveredDate(null)}
                          sx={hoveredDate === day.date ? { bgcolor: "action.selected" } : undefined}
                        >
                          <TableCell>{day.date}</TableCell>
                          <TableCell>{day.salesQuantity}</TableCell>
                          <TableCell>{formatMoney(day.salesAmount)}</TableCell>
                          <TableCell>{day.lossQuantity}</TableCell>
                          <TableCell>{formatMoney(day.lossAmount)}</TableCell>
                          <TableCell>{day.receiptQuantity}</TableCell>
                          <TableCell>{formatMoney(day.receiptAmount)}</TableCell>
                          <TableCell>{day.stockQuantity}</TableCell>
                          <TableCell>{formatMoney(day.stockAmount)}</TableCell>
                          <TableCell>{formatMoney(day.salesProfit)}</TableCell>
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                  {missingRowsCount > 0 && (
                    <Box
                      sx={{
                        height: missingRowsCount * TABLE_ROW_HEIGHT_PX,
                        bgcolor: "common.white",
                        border: 1,
                        borderTop: 0,
                        borderColor: "divider",
                      }}
                    />
                  )}
                  </Stack>
                ) : hasMatchedData ? (
                  <Alert severity="info">В выбранном периоде нет операций.</Alert>
                ) : (
                  <Alert severity="info">
                    По выбранным фильтрам и периоду товары не найдены.
                  </Alert>
                )}
              </Stack>
            )}
          </Stack>
        </CardContent>
      </Card>
    </Stack>
  );
}
