import { useMemo, useState } from "react";
import {
  Alert,
  Button,
  Card,
  CardContent,
  Grid,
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
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { ProductDto, StoreReportDto } from "../../types";

interface OperationsViewProps {
  activeStoreId: number | null;
  activeStoreTitle: string | null;
  products: ProductDto[];
}

function today(): string {
  return new Date().toISOString().slice(0, 10);
}

export function OperationsView({ activeStoreId, activeStoreTitle, products }: OperationsViewProps) {
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [report, setReport] = useState<StoreReportDto | null>(null);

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
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Показатель</TableCell>
                    <TableCell>Значение</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  <TableRow>
                    <TableCell>Период</TableCell>
                    <TableCell>
                      {report.from} - {report.to}
                    </TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Остаток (кол-во)</TableCell>
                    <TableCell>{report.currentStockQuantity}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Остаток (стоимость)</TableCell>
                    <TableCell>{report.currentStockCost}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Продано (кол-во)</TableCell>
                    <TableCell>{report.statistics.soldQuantity}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Выручка от продаж</TableCell>
                    <TableCell>{report.statistics.salesRevenue}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Себестоимость продаж</TableCell>
                    <TableCell>{report.statistics.salesCost}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Прибыль</TableCell>
                    <TableCell>{report.statistics.salesProfit}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Списано (кол-во)</TableCell>
                    <TableCell>{report.statistics.lostQuantity}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Себестоимость списания</TableCell>
                    <TableCell>{report.statistics.lossCost}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Поступило (кол-во)</TableCell>
                    <TableCell>{report.statistics.receiptQuantity}</TableCell>
                  </TableRow>
                  <TableRow>
                    <TableCell>Стоимость поступлений</TableCell>
                    <TableCell>{report.statistics.receiptsCost}</TableCell>
                  </TableRow>
                </TableBody>
              </Table>
            )}
          </Stack>
        </CardContent>
      </Card>
    </Stack>
  );
}
