import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import {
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
  AutomaticOrderDto,
  CategoryDto,
  GroupDto,
  DailyLossDto,
  ProducerDto,
  ProductDto,
  StockItemDto,
  StockItemStatisticsDto,
  StoreReportDto,
} from "../../types";
import {
  AUTOCOMPLETE_LIMIT,
  buildChartRows,
  DICTIONARY_LIMIT,
  formatMoney,
  formatShortDate,
  TABLE_PAGE_SIZE,
  TABLE_ROW_HEIGHT_PX,
  today,
} from "./utils";
import { OperationsCreateSection } from "./components/OperationsCreateSection";
import { AnalyticsSection } from "./components/AnalyticsSection";
import { WarehouseActionsSection } from "./components/WarehouseActionsSection";

interface OperationsViewProps {
  activeStoreId: number | null;
  activeStoreTitle: string | null;
  products: ProductDto[];
  mode?: "operations" | "statistics" | "all";
  canEdit?: boolean;
}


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


export function OperationsView({ activeStoreId, activeStoreTitle, products, mode = "all", canEdit = true }: OperationsViewProps) {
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
  const [expiredLossesDate, setExpiredLossesDate] = useState(today());
  const [expiredLosses, setExpiredLosses] = useState<DailyLossDto[]>([]);
  const [expiredLossesLoading, setExpiredLossesLoading] = useState(false);
  const [automaticOrdersForm, setAutomaticOrdersForm] = useState({
    asOf: today(),
    analysisDays: "14",
    coverageDays: "7",
  });
  const [automaticOrders, setAutomaticOrders] = useState<AutomaticOrderDto[]>([]);
  const [automaticOrdersLoading, setAutomaticOrdersLoading] = useState(false);
  const [automaticOrdersRequested, setAutomaticOrdersRequested] = useState(false);
  const automaticOrdersRequestId = useRef(0);

  const [saleForm, setSaleForm] = useState({
    product: null as ProductDto | null,
    group: null as GroupDto | null,
    groupInput: "",
    date: today(),
    quantity: "1",
    unitPrice: "0",
  });
  const [lossForm, setLossForm] = useState({
    product: null as ProductDto | null,
    group: null as GroupDto | null,
    groupInput: "",
    date: today(),
    quantity: "1",
  });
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
  const loadStoreData = useCallback(async (storeId: number) => {
    const [loadedGroups, loadedInventory] = await Promise.all([
      groceryApi.getGroups(storeId),
      groceryApi.getInventory(storeId),
    ]);
    setGroups(loadedGroups);
    setInventoryItems(loadedInventory);
  }, []);
  const saleGroupOptions = useMemo(() => {
    if (!saleForm.product) return [];
    const ids = new Set<number>();
    let hasNoGroup = false;
    inventoryItems.forEach((item) => {
      if (item.count <= 0) return;
      if (item.product.id !== saleForm.product!.id) return;
      if (!item.groupId) {
        hasNoGroup = true;
        return;
      }
      ids.add(item.groupId);
    });
    const options = groups.filter((g) => ids.has(g.id));
    if (hasNoGroup && selectedStoreId) {
      options.unshift({ id: 0, storeId: selectedStoreId, title: "Без отдела" });
    }
    return options;
  }, [groups, inventoryItems, saleForm.product, selectedStoreId]);
  const lossGroupOptions = useMemo(() => {
    if (!lossForm.product) return [];
    const ids = new Set<number>();
    let hasNoGroup = false;
    inventoryItems.forEach((item) => {
      if (item.count <= 0) return;
      if (item.product.id !== lossForm.product!.id) return;
      if (!item.groupId) {
        hasNoGroup = true;
        return;
      }
      ids.add(item.groupId);
    });
    const options = groups.filter((g) => ids.has(g.id));
    if (hasNoGroup && selectedStoreId) {
      options.unshift({ id: 0, storeId: selectedStoreId, title: "Без отдела" });
    }
    return options;
  }, [groups, inventoryItems, lossForm.product, selectedStoreId]);
  const receiptProductIsInInventory = useMemo(
    () => false,
    [],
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
    automaticOrdersRequestId.current += 1;
    setAutomaticOrders([]);
    setAutomaticOrdersRequested(false);
    setAutomaticOrdersLoading(false);
    if (!selectedStoreId) {
      setGroups([]);
      setInventoryItems([]);
      return;
    }
    void loadStoreData(selectedStoreId)
      .catch(() => {
        setGroups([]);
        setInventoryItems([]);
      });
  }, [loadStoreData, selectedStoreId]);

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
    if (!saleForm.group) {
      setError("Выберите отдел для продажи.");
      return;
    }
    const groupId = saleForm.group.id === 0 ? null : saleForm.group.id;
    const result = withStoreValidation((id) =>
      groceryApi
        .createSale(id, {
          productId: saleForm.product.id,
          groupId,
          date: saleForm.date,
          quantity: Number(saleForm.quantity),
          unitPrice: Number(saleForm.unitPrice),
        })
        .then(async () => {
          await loadStoreData(id);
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
    if (!lossForm.group) {
      setError("Выберите отдел для списания.");
      return;
    }
    const groupId = lossForm.group.id === 0 ? null : lossForm.group.id;
    const result = withStoreValidation((id) =>
      groceryApi
        .createLoss(id, {
          productId: lossForm.product.id,
          groupId,
          date: lossForm.date,
          quantity: Number(lossForm.quantity),
        })
        .then(async () => {
          await loadStoreData(id);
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
      let groupId = receiptForm.group?.id ?? null;
      if (groupId === 0) groupId = null;

      if (receiptForm.groupInput.trim() && !groupId) {
        const typedGroupTitle = receiptForm.groupInput.trim();
        const existingGroup = groups.find((group) => group.title.trim().toLowerCase() === typedGroupTitle.toLowerCase());
        if (existingGroup) {
          groupId = existingGroup.id;
        } else {
          const createdGroup = await groceryApi.createGroup(id, { title: typedGroupTitle });
          groupId = createdGroup.id;
          setGroups((prev) => [...prev, createdGroup]);
        }
      }

      if (groupId !== null) {
        const exists = inventoryItems.some((item) => item.product.id === productId && item.groupId === groupId);
        if (!exists) {
          const numericQuantity = Number(receiptForm.quantity);
          const numericCost = Number(receiptForm.cost);
          const unitCost =
            Number.isFinite(numericQuantity) && numericQuantity > 0 && Number.isFinite(numericCost)
              ? Math.round((numericCost / numericQuantity) * 100) / 100
              : 0;
          await groceryApi.createStockItem(id, { productId, cost: unitCost, count: 0, groupId });
        }
      }

      await groceryApi.createReceipt(id, {
        productId,
        groupId,
        date: receiptForm.date,
        quantity: Number(receiptForm.quantity),
        cost: Number(receiptForm.cost),
      });

      await loadStoreData(id);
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

  const handleWriteOffExpiredStock = async () => {
    setError(null);
    setSuccess(null);
    if (!selectedStoreId) {
      setError("Сначала выберите магазин.");
      return;
    }

    setExpiredLossesLoading(true);
    try {
      const losses = await groceryApi.writeOffExpiredStock(selectedStoreId, expiredLossesDate);
      setExpiredLosses(losses);
      await loadStoreData(selectedStoreId);
      setSuccess(losses.length > 0 ? `Списано просроченных позиций: ${losses.length}.` : "Просроченных позиций не найдено.");
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось списать просроченные товары.");
    } finally {
      setExpiredLossesLoading(false);
    }
  };

  const handleLoadAutomaticOrders = async () => {
    setError(null);
    setSuccess(null);
    if (!selectedStoreId) {
      setError("Сначала выберите магазин.");
      return;
    }

    const analysisDays = Number(automaticOrdersForm.analysisDays);
    const coverageDays = Number(automaticOrdersForm.coverageDays);
    if (!Number.isInteger(analysisDays) || analysisDays <= 0) {
      setError("Период анализа должен быть целым числом больше 0.");
      return;
    }
    if (!Number.isInteger(coverageDays) || coverageDays <= 0) {
      setError("Покрытие должно быть целым числом больше 0.");
      return;
    }

    const requestId = ++automaticOrdersRequestId.current;
    setAutomaticOrdersLoading(true);
    setAutomaticOrdersRequested(false);
    try {
      const orders = await groceryApi.getAutomaticOrders(selectedStoreId, {
        asOf: automaticOrdersForm.asOf,
        analysisDays,
        coverageDays,
      });
      if (requestId !== automaticOrdersRequestId.current) return;
      setAutomaticOrders(orders);
      setAutomaticOrdersRequested(true);
      setSuccess(orders.length > 0 ? `Найдено позиций для автозаказа: ${orders.length}.` : "Товары для автозаказа не найдены.");
    } catch (e) {
      if (requestId !== automaticOrdersRequestId.current) return;
      setAutomaticOrders([]);
      setError(e instanceof ApiError ? e.message : "Не удалось рассчитать автозаказ.");
    } finally {
      if (requestId === automaticOrdersRequestId.current) setAutomaticOrdersLoading(false);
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
        <Stack spacing={2}>
          {canEdit && <OperationsCreateSection
            disabled={disabled}
            products={products}
            inventoryProducts={inventoryProducts}
            groups={groups}
            saleGroupOptions={saleGroupOptions}
            lossGroupOptions={lossGroupOptions}
            saleForm={saleForm}
            lossForm={lossForm}
            receiptForm={receiptForm}
            receiptProductIsInInventory={receiptProductIsInInventory}
            productFilterOptions={productFilterOptions}
            groupFilterOptions={groupFilterOptions}
            setSaleForm={setSaleForm}
            setLossForm={setLossForm}
            setReceiptForm={setReceiptForm}
            onCreateReceipt={handleCreateReceipt}
            onCreateSale={handleCreateSale}
            onCreateLoss={handleCreateLoss}
          />}
          <WarehouseActionsSection
            disabled={disabled}
            canWriteOff={canEdit}
            expiredLossesDate={expiredLossesDate}
            expiredLosses={expiredLosses}
            expiredLossesLoading={expiredLossesLoading}
            onExpiredLossesDateChange={setExpiredLossesDate}
            onWriteOffExpiredStock={handleWriteOffExpiredStock}
            automaticOrdersForm={automaticOrdersForm}
            automaticOrders={automaticOrders}
            automaticOrdersLoading={automaticOrdersLoading}
            automaticOrdersRequested={automaticOrdersRequested}
            onAutomaticOrdersFormChange={(updater) => {
              automaticOrdersRequestId.current += 1;
              setAutomaticOrdersForm(updater);
              setAutomaticOrders([]);
              setAutomaticOrdersRequested(false);
              setAutomaticOrdersLoading(false);
              setError(null);
              setSuccess(null);
            }}
            onLoadAutomaticOrders={handleLoadAutomaticOrders}
          />
        </Stack>
      )}

      {showStatistics && (
        <AnalyticsSection
          disabled={disabled}
          analyticsTab={analyticsTab}
          setAnalyticsTab={setAnalyticsTab}
          statisticsForm={statisticsForm}
          setStatisticsForm={setStatisticsForm}
          topForm={topForm}
          setTopForm={setTopForm}
          topCount={topCount}
          setTopCount={setTopCount}
          groups={groups}
          categories={categories}
          producers={producers}
          products={products}
          report={report}
          chartRows={chartRows}
          highlightedAxis={highlightedAxis}
          handleChartHoverChange={handleChartHoverChange}
          hasMatchedData={hasMatchedData}
          pagedTableRows={pagedTableRows}
          totalTablePages={totalTablePages}
          tablePage={tablePage}
          setTablePage={setTablePage}
          hoveredDate={hoveredDate}
          setHoveredDate={setHoveredDate}
          missingRowsCount={missingRowsCount}
          tableRowHeightPx={TABLE_ROW_HEIGHT_PX}
          topLoading={topLoading}
          topProducts={topProducts}
          antiTopProducts={antiTopProducts}
          onLoadStatistics={handleLoadStatistics}
          onLoadTopProducts={handleLoadTopProducts}
          formatMoney={formatMoney}
          formatShortDate={formatShortDate}
          productFilterOptions={productFilterOptions}
          groupFilterOptions={groupFilterOptions}
          categoryFilterOptions={categoryFilterOptions}
          producerFilterOptions={producerFilterOptions}
        />
      )}
    </Stack>
  );
}
