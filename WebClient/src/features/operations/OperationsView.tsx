import { useEffect, useMemo, useState } from "react";
import {
  Autocomplete,
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Divider,
  Grid,
  IconButton,
  Stack,
  Tab,
  Table,
  TableBody,
  TableCell,
  TableHead,
  Tabs,
  TableRow,
  TextField,
  Typography,
} from "@mui/material";
import { createFilterOptions } from "@mui/material/Autocomplete";
import { LineChart } from "@mui/x-charts/LineChart";
import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import ArrowForwardIosIcon from "@mui/icons-material/ArrowForwardIos";
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type {
  CategoryDto,
  GroupDto,
  ProducerDto,
  ProductDto,
  StockItemDto,
  StockItemStatisticsDto,
  StoreReportDto,
} from "../../types";

interface OperationsViewProps {
  activeStoreId: number | null;
  activeStoreTitle: string | null;
  products: ProductDto[];
  mode?: "operations" | "statistics" | "all";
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
const DICTIONARY_LIMIT = 500;
const AUTOCOMPLETE_LIMIT = 10;

const productFilterOptions = createFilterOptions<ProductDto>({
  matchFrom: "any",
  stringify: (option) => option.title,
  limit: AUTOCOMPLETE_LIMIT,
});
const groupFilterOptions = createFilterOptions<GroupDto>({
  matchFrom: "any",
  stringify: (option) => option.title,
  limit: AUTOCOMPLETE_LIMIT,
});
const categoryFilterOptions = createFilterOptions<CategoryDto>({
  matchFrom: "any",
  stringify: (option) => option.title,
  limit: AUTOCOMPLETE_LIMIT,
});
const producerFilterOptions = createFilterOptions<ProducerDto>({
  matchFrom: "any",
  stringify: (option) => option.title,
  limit: AUTOCOMPLETE_LIMIT,
});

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

export function OperationsView({ activeStoreId, activeStoreTitle, products, mode = "all" }: OperationsViewProps) {
  const showOperations = mode === "operations" || mode === "all";
  const showStatistics = mode === "statistics" || mode === "all";
  const [analyticsTab, setAnalyticsTab] = useState(0);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [report, setReport] = useState<StoreReportDto | null>(null);
  const [topProducts, setTopProducts] = useState<StockItemStatisticsDto[]>([]);
  const [antiTopProducts, setAntiTopProducts] = useState<StockItemStatisticsDto[]>([]);
  const [topLoading, setTopLoading] = useState(false);
  const [hoveredDate, setHoveredDate] = useState<string | null>(null);
  const [tablePage, setTablePage] = useState(0);
  const [topCount, setTopCount] = useState("5");
  const [groups, setGroups] = useState<GroupDto[]>([]);
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [producers, setProducers] = useState<ProducerDto[]>([]);
  const [inventoryItems, setInventoryItems] = useState<StockItemDto[]>([]);

  const [saleForm, setSaleForm] = useState({ product: null as ProductDto | null, date: today(), quantity: "1", unitPrice: "0" });
  const [lossForm, setLossForm] = useState({ product: null as ProductDto | null, date: today(), quantity: "1" });
  const [receiptForm, setReceiptForm] = useState({
    product: null as ProductDto | null,
    date: today(),
    quantity: "1",
    cost: "0",
    group: null as GroupDto | null,
    groupInput: "",
  });
  const [statisticsForm, setStatisticsForm] = useState({
    from: "",
    to: "",
    product: null as ProductDto | null,
    department: null as GroupDto | null,
    category: null as CategoryDto | null,
    producer: null as ProducerDto | null,
  });
  const [topForm, setTopForm] = useState({
    from: "",
    to: "",
    department: null as GroupDto | null,
    category: null as CategoryDto | null,
    producer: null as ProducerDto | null,
  });

  const selectedStoreId = useMemo(() => activeStoreId, [activeStoreId]);
  const disabled = selectedStoreId === null;
  const inventoryProducts = useMemo(
    () => products.filter((product) => inventoryItems.some((item) => item.product.id === product.id && item.count > 0)),
    [inventoryItems, products],
  );
  const receiptProductIsInInventory = useMemo(
    () => !!receiptForm.product && inventoryItems.some((item) => item.product.id === receiptForm.product!.id),
    [inventoryItems, receiptForm.product],
  );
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

  useEffect(() => {
    if (!selectedStoreId) {
      setGroups([]);
      setInventoryItems([]);
      return;
    }
    void Promise.all([
      groceryApi.getGroups(selectedStoreId),
      groceryApi.getInventory(selectedStoreId),
    ])
      .then(([loadedGroups, loadedInventory]) => {
        setGroups(loadedGroups);
        setInventoryItems(loadedInventory);
      })
      .catch(() => {
        setGroups([]);
        setInventoryItems([]);
      });
  }, [selectedStoreId]);

  useEffect(() => {
    void Promise.all([
      groceryApi.getCategories({ limit: DICTIONARY_LIMIT }),
      groceryApi.getProducers({ limit: DICTIONARY_LIMIT }),
    ])
      .then(([c, p]) => {
        setCategories(c);
        setProducers(p);
      })
      .catch(() => {
        setCategories([]);
        setProducers([]);
      });
  }, []);

  const getProductTitleById = (id: number): string => {
    const product = products.find((item) => item.id === id);
    return product ? product.title : "Товар";
  };

  const handleCreateSale = async () => {
    setError(null);
    setSuccess(null);
    if (!saleForm.product) {
      setError("Выберите товар для продажи.");
      return;
    }
    const result = withStoreValidation((id) =>
      groceryApi.createSale(id, {
        productId: saleForm.product.id,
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
    if (!lossForm.product) {
      setError("Выберите товар для списания.");
      return;
    }
    const result = withStoreValidation((id) =>
      groceryApi.createLoss(id, {
        productId: lossForm.product.id,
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
    if (!receiptForm.product) {
      setError("Выберите товар для поступления.");
      return;
    }
    const result = withStoreValidation(async (id) => {
      const productId = receiptForm.product!.id;
      await groceryApi.createReceipt(id, {
        productId,
        date: receiptForm.date,
        quantity: Number(receiptForm.quantity),
        cost: Number(receiptForm.cost),
      });

      const existsInInventory = inventoryItems.some((item) => item.product.id === productId);
      if (!existsInInventory) {
        let groupId = receiptForm.group?.id ?? null;
        const typedGroupTitle = receiptForm.groupInput.trim();
        if (!groupId && typedGroupTitle) {
          const existingGroup = groups.find(
            (group) => group.title.trim().toLowerCase() === typedGroupTitle.toLowerCase(),
          );
          if (existingGroup) {
            groupId = existingGroup.id;
          } else {
            const createdGroup = await groceryApi.createGroup(id, { title: typedGroupTitle });
            groupId = createdGroup.id;
            setGroups((prev) => [...prev, createdGroup]);
          }
        }

        if (groupId) {
          const updatedInventory = await groceryApi.getInventory(id);
          const newItem = updatedInventory.find((item) => item.product.id === productId);
          if (newItem) {
            await groceryApi.updateStockItem(id, productId, { groupId });
          }
        }
      }

      const refreshedInventory = await groceryApi.getInventory(id);
      setInventoryItems(refreshedInventory);
    });
    if (!result) return;
    try {
      await result;
      setSuccess("Поступление успешно зарегистрировано.");
      setReceiptForm((prev) => ({ ...prev, group: null, groupInput: "" }));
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
        productId: statisticsForm.product?.id,
        departmentId: statisticsForm.department?.id,
        categoryId: statisticsForm.category?.id,
        producerId: statisticsForm.producer?.id,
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

  const handleLoadTopProducts = async () => {
    setError(null);
    setSuccess(null);

    const parsedTopCount = Number(topCount);
    const safeTopCount = Number.isFinite(parsedTopCount) && parsedTopCount > 0 ? parsedTopCount : 5;

    const topRequest = withStoreValidation((id) =>
      groceryApi.getTopProducts(id, {
        from: topForm.from || undefined,
        to: topForm.to || undefined,
        departmentId: topForm.department?.id,
        categoryId: topForm.category?.id,
        producerId: topForm.producer?.id,
        desc: true,
        count: safeTopCount,
      }),
    );
    const antiTopRequest = withStoreValidation((id) =>
      groceryApi.getTopProducts(id, {
        from: topForm.from || undefined,
        to: topForm.to || undefined,
        departmentId: topForm.department?.id,
        categoryId: topForm.category?.id,
        producerId: topForm.producer?.id,
        desc: false,
        count: safeTopCount,
      }),
    );
    if (!topRequest || !antiTopRequest) return;

    try {
      setTopLoading(true);
      const [top, antiTop] = await Promise.all([topRequest, antiTopRequest]);
      setTopProducts(top);
      setAntiTopProducts(antiTop);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить топ товаров.");
    } finally {
      setTopLoading(false);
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
      <Typography variant="h5">{showOperations && !showStatistics ? "Операции" : "Статистика"}</Typography>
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

      {showOperations && (
      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Поступление за день</Typography>
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={productFilterOptions}
                  options={products}
                  value={receiptForm.product}
                  onChange={(_, value) => setReceiptForm((prev) => ({ ...prev, product: value, group: null, groupInput: "" }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => <TextField {...params} size="small" label="Товар" helperText=" " />}
                />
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
                <Autocomplete
                  freeSolo
                  clearOnBlur={false}
                  forcePopupIcon={false}
                  filterOptions={groupFilterOptions}
                  options={groups}
                  value={receiptForm.group}
                  inputValue={receiptForm.groupInput}
                  onInputChange={(_, value, reason) => {
                    if (reason === "reset" && !value) return;
                    setReceiptForm((prev) => ({ ...prev, groupInput: value }));
                    if (receiptForm.group && receiptForm.group.title.trim().toLowerCase() !== value.trim().toLowerCase()) {
                      setReceiptForm((prev) => ({ ...prev, group: null }));
                    }
                  }}
                  onChange={(_, value) =>
                    setReceiptForm((prev) => ({
                      ...prev,
                      group: typeof value === "string" ? null : value,
                      groupInput: typeof value === "string" ? value : (value?.title ?? prev.groupInput),
                    }))
                  }
                  getOptionLabel={(option) => (typeof option === "string" ? option : option.title)}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled || !receiptForm.product || receiptProductIsInInventory}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Отдел для нового товара"
                      helperText={
                        !receiptForm.product
                          ? "Сначала выберите товар."
                          : receiptProductIsInInventory
                            ? "Товар уже есть на складе: отдел менять здесь не требуется."
                            : receiptForm.groupInput.trim() &&
                                !receiptForm.group &&
                                !groups.some((g) => g.title.trim().toLowerCase() === receiptForm.groupInput.trim().toLowerCase())
                              ? "Будет создан новый отдел."
                              : " "
                      }
                    />
                  )}
                />
                <Button variant="contained" onClick={handleCreateReceipt} disabled={disabled}>
                  Зарегистрировать поступление
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Продажа за день</Typography>
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={productFilterOptions}
                  options={inventoryProducts}
                  value={saleForm.product}
                  onChange={(_, value) => setSaleForm((prev) => ({ ...prev, product: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Товар"
                      helperText={!disabled && inventoryProducts.length === 0 ? "На складе нет доступных товаров." : " "}
                    />
                  )}
                />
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
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={productFilterOptions}
                  options={inventoryProducts}
                  value={lossForm.product}
                  onChange={(_, value) => setLossForm((prev) => ({ ...prev, product: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Товар"
                      helperText={!disabled && inventoryProducts.length === 0 ? "На складе нет доступных товаров." : " "}
                    />
                  )}
                />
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
      </Grid>
      )}

      {showStatistics && (
      <Card>
        <CardContent>
          <Tabs value={analyticsTab} onChange={(_, value: number) => setAnalyticsTab(value)} sx={{ mb: 2 }}>
            <Tab label="Статистика" />
            <Tab label="Топ товары" />
          </Tabs>

          {analyticsTab === 0 && (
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
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={productFilterOptions}
                  options={products}
                  value={statisticsForm.product}
                  onChange={(_, value) => setStatisticsForm((prev) => ({ ...prev, product: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => <TextField {...params} size="small" label="Товар" />}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={groupFilterOptions}
                  options={groups}
                  value={statisticsForm.department}
                  onChange={(_, value) => setStatisticsForm((prev) => ({ ...prev, department: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => <TextField {...params} size="small" label="Отдел" />}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={categoryFilterOptions}
                  options={categories}
                  value={statisticsForm.category}
                  onChange={(_, value) => setStatisticsForm((prev) => ({ ...prev, category: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => <TextField {...params} size="small" label="Категория" />}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={producerFilterOptions}
                  options={producers}
                  value={statisticsForm.producer}
                  onChange={(_, value) => setStatisticsForm((prev) => ({ ...prev, producer: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={disabled}
                  renderInput={(params) => <TextField {...params} size="small" label="Производитель" />}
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
          )}

          {analyticsTab === 1 && (
            <Stack spacing={1.5}>
              <Typography variant="h6">Лидеры по прибыли и убыточные</Typography>
              <Grid container spacing={1}>
                <Grid size={{ xs: 12, md: 2 }}>
                  <TextField
                    size="small"
                    type="date"
                    fullWidth
                    label="С"
                    slotProps={{ inputLabel: { shrink: true } }}
                    disabled={disabled}
                    value={topForm.from}
                    onChange={(event) => setTopForm((prev) => ({ ...prev, from: event.target.value }))}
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
                    value={topForm.to}
                    onChange={(event) => setTopForm((prev) => ({ ...prev, to: event.target.value }))}
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 2 }}>
                  <Autocomplete
                    forcePopupIcon={false}
                    filterOptions={groupFilterOptions}
                    options={groups}
                    value={topForm.department}
                    onChange={(_, value) => setTopForm((prev) => ({ ...prev, department: value }))}
                    getOptionLabel={(option) => option.title}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    disabled={disabled}
                    renderInput={(params) => <TextField {...params} size="small" label="Отдел" />}
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 2 }}>
                  <Autocomplete
                    forcePopupIcon={false}
                    filterOptions={categoryFilterOptions}
                    options={categories}
                    value={topForm.category}
                    onChange={(_, value) => setTopForm((prev) => ({ ...prev, category: value }))}
                    getOptionLabel={(option) => option.title}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    disabled={disabled}
                    renderInput={(params) => <TextField {...params} size="small" label="Категория" />}
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 2 }}>
                  <Autocomplete
                    forcePopupIcon={false}
                    filterOptions={producerFilterOptions}
                    options={producers}
                    value={topForm.producer}
                    onChange={(_, value) => setTopForm((prev) => ({ ...prev, producer: value }))}
                    getOptionLabel={(option) => option.title}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    disabled={disabled}
                    renderInput={(params) => <TextField {...params} size="small" label="Производитель" />}
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 2 }}>
                  <TextField
                    size="small"
                    type="number"
                    fullWidth
                    label="ТОП N"
                    disabled={disabled}
                    value={topCount}
                    onChange={(event) => setTopCount(event.target.value)}
                  />
                </Grid>
              </Grid>
              <Button variant="outlined" onClick={handleLoadTopProducts} disabled={disabled}>
                Загрузить топ товары
              </Button>

              <Grid container spacing={2}>
                <Grid size={{ xs: 12, md: 6 }}>
                  <Card variant="outlined">
                    <CardContent>
                      <Typography variant="subtitle2" sx={{ mb: 1 }}>
                        Лидеры по прибыли
                      </Typography>
                      {topLoading ? (
                        <Typography variant="body2" color="text.secondary">
                          Загрузка...
                        </Typography>
                      ) : topProducts.length === 0 ? (
                        <Typography variant="body2" color="text.secondary">
                          Нет данных.
                        </Typography>
                      ) : (
                        <Table size="small">
                          <TableHead>
                            <TableRow>
                              <TableCell>Товар</TableCell>
                              <TableCell>Отдел</TableCell>
                              <TableCell>Кол-во</TableCell>
                              <TableCell>Прибыль</TableCell>
                            </TableRow>
                          </TableHead>
                          <TableBody>
                            {topProducts.map((item) => (
                              <TableRow key={`top-${item.id}-${item.groupId ?? "none"}`}>
                                <TableCell>{getProductTitleById(item.id)}</TableCell>
                                <TableCell>{item.groupTitle ?? "-"}</TableCell>
                                <TableCell>{item.count}</TableCell>
                                <TableCell>{formatMoney(item.income - item.sumCost)}</TableCell>
                              </TableRow>
                            ))}
                          </TableBody>
                        </Table>
                      )}
                    </CardContent>
                  </Card>
                </Grid>
                <Grid size={{ xs: 12, md: 6 }}>
                  <Card variant="outlined">
                    <CardContent>
                      <Typography variant="subtitle2" sx={{ mb: 1 }}>
                        Убыточные
                      </Typography>
                      {topLoading ? (
                        <Typography variant="body2" color="text.secondary">
                          Загрузка...
                        </Typography>
                      ) : antiTopProducts.length === 0 ? (
                        <Typography variant="body2" color="text.secondary">
                          Нет данных.
                        </Typography>
                      ) : (
                        <Table size="small">
                          <TableHead>
                            <TableRow>
                              <TableCell>Товар</TableCell>
                              <TableCell>Отдел</TableCell>
                              <TableCell>Кол-во</TableCell>
                              <TableCell>Прибыль</TableCell>
                            </TableRow>
                          </TableHead>
                          <TableBody>
                            {antiTopProducts.map((item) => (
                              <TableRow key={`anti-${item.id}-${item.groupId ?? "none"}`}>
                                <TableCell>{getProductTitleById(item.id)}</TableCell>
                                <TableCell>{item.groupTitle ?? "-"}</TableCell>
                                <TableCell>{item.count}</TableCell>
                                <TableCell>{formatMoney(item.income - item.sumCost)}</TableCell>
                              </TableRow>
                            ))}
                          </TableBody>
                        </Table>
                      )}
                    </CardContent>
                  </Card>
                </Grid>
              </Grid>
            </Stack>
          )}
        </CardContent>
      </Card>
      )}
    </Stack>
  );
}
