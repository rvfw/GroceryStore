import { Alert, Box, Button, Card, CardContent, Divider, Grid, IconButton, Stack, Tab, Table, TableBody, TableCell, TableHead, Tabs, TableRow, TextField, Typography } from "@mui/material";
import { Autocomplete } from "@mui/material";
import { LineChart } from "@mui/x-charts/LineChart";
import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import ArrowForwardIosIcon from "@mui/icons-material/ArrowForwardIos";
import type { CategoryDto, GroupDto, ProducerDto, ProductDto, StockItemStatisticsDto, StoreReportDto } from "../../../types";
import type { DailyChartRow } from "../utils";

interface AnalyticsSectionProps {
  disabled: boolean;
  analyticsTab: number;
  setAnalyticsTab: (value: number) => void;
  statisticsForm: {
    from: string;
    to: string;
    product: ProductDto | null;
    department: GroupDto | null;
    category: CategoryDto | null;
    producer: ProducerDto | null;
  };
  setStatisticsForm: (updater: (prev: {
    from: string;
    to: string;
    product: ProductDto | null;
    department: GroupDto | null;
    category: CategoryDto | null;
    producer: ProducerDto | null;
  }) => {
    from: string;
    to: string;
    product: ProductDto | null;
    department: GroupDto | null;
    category: CategoryDto | null;
    producer: ProducerDto | null;
  }) => void;
  topForm: {
    from: string;
    to: string;
    department: GroupDto | null;
    category: CategoryDto | null;
    producer: ProducerDto | null;
  };
  setTopForm: (updater: (prev: {
    from: string;
    to: string;
    department: GroupDto | null;
    category: CategoryDto | null;
    producer: ProducerDto | null;
  }) => {
    from: string;
    to: string;
    department: GroupDto | null;
    category: CategoryDto | null;
    producer: ProducerDto | null;
  }) => void;
  topCount: string;
  setTopCount: (value: string) => void;
  groups: GroupDto[];
  categories: CategoryDto[];
  producers: ProducerDto[];
  products: ProductDto[];
  report: StoreReportDto | null;
  chartRows: DailyChartRow[];
  highlightedAxis: Array<{ axisId: string; dataIndex: number }>;
  handleChartHoverChange: (axisItems: Array<{ axisId: string | number; dataIndex: number }>) => void;
  hasMatchedData: boolean;
  pagedTableRows: DailyChartRow[];
  totalTablePages: number;
  tablePage: number;
  setTablePage: (updater: (prev: number) => number) => void;
  hoveredDate: string | null;
  setHoveredDate: (value: string | null) => void;
  missingRowsCount: number;
  tableRowHeightPx: number;
  topLoading: boolean;
  topProducts: StockItemStatisticsDto[];
  antiTopProducts: StockItemStatisticsDto[];
  onLoadStatistics: () => void;
  onLoadTopProducts: () => void;
  formatMoney: (value: number) => string;
  formatShortDate: (date: string) => string;
  productFilterOptions: (options: ProductDto[], state: { inputValue: string }) => ProductDto[];
  groupFilterOptions: (options: GroupDto[], state: { inputValue: string }) => GroupDto[];
  categoryFilterOptions: (options: CategoryDto[], state: { inputValue: string }) => CategoryDto[];
  producerFilterOptions: (options: ProducerDto[], state: { inputValue: string }) => ProducerDto[];
}

export function AnalyticsSection(props: AnalyticsSectionProps) {
  const getProductTitleById = (id: number): string => props.products.find((item) => item.id === id)?.title ?? "Товар";

  return (
    <Card>
      <CardContent>
        <Tabs value={props.analyticsTab} onChange={(_, value: number) => props.setAnalyticsTab(value)} sx={{ mb: 2 }}>
          <Tab label="Статистика" />
          <Tab label="Топ товары" />
        </Tabs>

        {props.analyticsTab === 0 && (
          <Stack spacing={1.5}>
            <Typography variant="h6">Статистика</Typography>
            <Grid container spacing={1}>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField size="small" type="date" fullWidth label="С" slotProps={{ inputLabel: { shrink: true } }} disabled={props.disabled} value={props.statisticsForm.from} onChange={(event) => props.setStatisticsForm((prev) => ({ ...prev, from: event.target.value }))} />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <TextField size="small" type="date" fullWidth label="По" slotProps={{ inputLabel: { shrink: true } }} disabled={props.disabled} value={props.statisticsForm.to} onChange={(event) => props.setStatisticsForm((prev) => ({ ...prev, to: event.target.value }))} />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete forcePopupIcon={false} filterOptions={props.productFilterOptions} options={props.products} value={props.statisticsForm.product} onChange={(_, value) => props.setStatisticsForm((prev) => ({ ...prev, product: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Товар" />} />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete forcePopupIcon={false} filterOptions={props.groupFilterOptions} options={props.groups} value={props.statisticsForm.department} onChange={(_, value) => props.setStatisticsForm((prev) => ({ ...prev, department: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Отдел" />} />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete forcePopupIcon={false} filterOptions={props.categoryFilterOptions} options={props.categories} value={props.statisticsForm.category} onChange={(_, value) => props.setStatisticsForm((prev) => ({ ...prev, category: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Категория" />} />
              </Grid>
              <Grid size={{ xs: 12, md: 2 }}>
                <Autocomplete forcePopupIcon={false} filterOptions={props.producerFilterOptions} options={props.producers} value={props.statisticsForm.producer} onChange={(_, value) => props.setStatisticsForm((prev) => ({ ...prev, producer: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Производитель" />} />
              </Grid>
            </Grid>
            <Button variant="outlined" onClick={props.onLoadStatistics} disabled={props.disabled}>Загрузить статистику</Button>

            {props.report && (
              <Stack spacing={2}>
                <Divider />
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 3 }}><Card variant="outlined"><CardContent><Typography variant="body2" color="text.secondary">Прибыль</Typography><Typography variant="h6">{props.formatMoney(props.report.statistics.salesProfit)}</Typography></CardContent></Card></Grid>
                  <Grid size={{ xs: 12, md: 3 }}><Card variant="outlined"><CardContent><Typography variant="body2" color="text.secondary">Выручка</Typography><Typography variant="h6">{props.formatMoney(props.report.statistics.salesRevenue)}</Typography></CardContent></Card></Grid>
                  <Grid size={{ xs: 12, md: 3 }}><Card variant="outlined"><CardContent><Typography variant="body2" color="text.secondary">Продано / Списано</Typography><Typography variant="h6">{props.report.statistics.soldQuantity} / {props.report.statistics.lostQuantity}</Typography></CardContent></Card></Grid>
                  <Grid size={{ xs: 12, md: 3 }}><Card variant="outlined"><CardContent><Typography variant="body2" color="text.secondary">Остаток на складе</Typography><Typography variant="h6">{props.report.currentStockQuantity}</Typography></CardContent></Card></Grid>
                </Grid>
                <Typography variant="body2" color="text.secondary">Период: {props.report.from} - {props.report.to}. Операций: продаж {props.report.sales.length}, списаний {props.report.losses.length}, поступлений {props.report.receipts.length}.</Typography>

                {props.hasMatchedData && props.chartRows.length > 0 && (
                  <Grid container spacing={2}>
                    {[
                      { title: "Продажи по дням", q: "salesQuantity" as const, a: "salesAmount" as const },
                      { title: "Списания по дням", q: "lossQuantity" as const, a: "lossAmount" as const },
                      { title: "Поступления по дням", q: "receiptQuantity" as const, a: "receiptAmount" as const },
                      { title: "Остаток по дням", q: "stockQuantity" as const, a: "stockAmount" as const },
                    ].map((chart) => (
                      <Grid key={chart.title} size={{ xs: 12, md: 6 }}>
                        <Card variant="outlined">
                          <CardContent>
                            <Typography variant="subtitle2" sx={{ mb: 1 }}>{chart.title}</Typography>
                            <LineChart
                              height={260}
                              axisHighlight={{ x: "line", y: "none" }}
                              highlightedAxis={props.highlightedAxis}
                              onHighlightedAxisChange={props.handleChartHoverChange}
                              xAxis={[{ id: "x", scaleType: "point", data: props.chartRows.map((row) => row.date), valueFormatter: props.formatShortDate }]}
                              yAxis={[{ id: "quantity", label: "Количество" }, { id: "amount", label: "Сумма, ₽", position: "right" }]}
                              series={[
                                { data: props.chartRows.map((row) => row[chart.q]), label: "Количество", yAxisId: "quantity" },
                                { data: props.chartRows.map((row) => row[chart.a]), label: "Сумма (₽)", yAxisId: "amount" },
                              ]}
                              margin={{ left: 40, right: 20, top: 20, bottom: 30 }}
                            />
                          </CardContent>
                        </Card>
                      </Grid>
                    ))}
                  </Grid>
                )}

                {props.hasMatchedData && props.pagedTableRows.length > 0 ? (
                  <Stack spacing={1}>
                    {props.totalTablePages > 1 && (
                      <Stack direction="row" spacing={1} alignItems="center">
                        <IconButton size="small" onClick={() => props.setTablePage((prev) => Math.max(prev - 1, 0))} disabled={props.tablePage === 0} aria-label="Предыдущая страница">
                          <ArrowBackIosNewIcon fontSize="small" />
                        </IconButton>
                        <IconButton size="small" onClick={() => props.setTablePage((prev) => Math.min(prev + 1, props.totalTablePages - 1))} disabled={props.tablePage >= props.totalTablePages - 1} aria-label="Следующая страница">
                          <ArrowForwardIosIcon fontSize="small" />
                        </IconButton>
                        <Typography variant="body2" color="text.secondary">Страница {props.tablePage + 1} из {props.totalTablePages}</Typography>
                      </Stack>
                    )}
                    <Table size="small">
                      <TableHead>
                        <TableRow>
                          <TableCell>Дата</TableCell><TableCell>Продажи (кол-во)</TableCell><TableCell>Продажи (сумма)</TableCell><TableCell>Списания (кол-во)</TableCell><TableCell>Списания (сумма)</TableCell><TableCell>Поступления (кол-во)</TableCell><TableCell>Поступления (сумма)</TableCell><TableCell>Остаток (кол-во)</TableCell><TableCell>Остаток (сумма)</TableCell><TableCell>Прибыль</TableCell>
                        </TableRow>
                      </TableHead>
                      <TableBody>
                        {props.pagedTableRows.map((day) => (
                          <TableRow key={day.date} hover onMouseEnter={() => props.setHoveredDate(day.date)} onMouseLeave={() => props.setHoveredDate(null)} sx={props.hoveredDate === day.date ? { bgcolor: "action.selected" } : undefined}>
                            <TableCell>{day.date}</TableCell><TableCell>{day.salesQuantity}</TableCell><TableCell>{props.formatMoney(day.salesAmount)}</TableCell><TableCell>{day.lossQuantity}</TableCell><TableCell>{props.formatMoney(day.lossAmount)}</TableCell><TableCell>{day.receiptQuantity}</TableCell><TableCell>{props.formatMoney(day.receiptAmount)}</TableCell><TableCell>{day.stockQuantity}</TableCell><TableCell>{props.formatMoney(day.stockAmount)}</TableCell><TableCell>{props.formatMoney(day.salesProfit)}</TableCell>
                          </TableRow>
                        ))}
                      </TableBody>
                    </Table>
                    {props.missingRowsCount > 0 && <Box sx={{ height: props.missingRowsCount * props.tableRowHeightPx, bgcolor: "common.white", border: 1, borderTop: 0, borderColor: "divider" }} />}
                  </Stack>
                ) : props.hasMatchedData ? (
                  <Alert severity="info">В выбранном периоде нет операций.</Alert>
                ) : (
                  <Alert severity="info">По выбранным фильтрам и периоду товары не найдены.</Alert>
                )}
              </Stack>
            )}
          </Stack>
        )}

        {props.analyticsTab === 1 && (
          <Stack spacing={1.5}>
            <Typography variant="h6">Лидеры по прибыли и убыточные</Typography>
            <Grid container spacing={1}>
              <Grid size={{ xs: 12, md: 2 }}><TextField size="small" type="date" fullWidth label="С" slotProps={{ inputLabel: { shrink: true } }} disabled={props.disabled} value={props.topForm.from} onChange={(event) => props.setTopForm((prev) => ({ ...prev, from: event.target.value }))} /></Grid>
              <Grid size={{ xs: 12, md: 2 }}><TextField size="small" type="date" fullWidth label="По" slotProps={{ inputLabel: { shrink: true } }} disabled={props.disabled} value={props.topForm.to} onChange={(event) => props.setTopForm((prev) => ({ ...prev, to: event.target.value }))} /></Grid>
              <Grid size={{ xs: 12, md: 2 }}><Autocomplete forcePopupIcon={false} filterOptions={props.groupFilterOptions} options={props.groups} value={props.topForm.department} onChange={(_, value) => props.setTopForm((prev) => ({ ...prev, department: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Отдел" />} /></Grid>
              <Grid size={{ xs: 12, md: 2 }}><Autocomplete forcePopupIcon={false} filterOptions={props.categoryFilterOptions} options={props.categories} value={props.topForm.category} onChange={(_, value) => props.setTopForm((prev) => ({ ...prev, category: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Категория" />} /></Grid>
              <Grid size={{ xs: 12, md: 2 }}><Autocomplete forcePopupIcon={false} filterOptions={props.producerFilterOptions} options={props.producers} value={props.topForm.producer} onChange={(_, value) => props.setTopForm((prev) => ({ ...prev, producer: value }))} getOptionLabel={(option) => option.title} isOptionEqualToValue={(option, value) => option.id === value.id} disabled={props.disabled} renderInput={(params) => <TextField {...params} size="small" label="Производитель" />} /></Grid>
              <Grid size={{ xs: 12, md: 2 }}><TextField size="small" type="number" fullWidth label="ТОП N" disabled={props.disabled} value={props.topCount} onChange={(event) => props.setTopCount(event.target.value)} /></Grid>
            </Grid>
            <Button variant="outlined" onClick={props.onLoadTopProducts} disabled={props.disabled}>Загрузить топ товары</Button>
            <Grid container spacing={2}>
              <Grid size={{ xs: 12, md: 6 }}>
                <Card variant="outlined"><CardContent><Typography variant="subtitle2" sx={{ mb: 1 }}>Лидеры по прибыли</Typography>{props.topLoading ? <Typography variant="body2" color="text.secondary">Загрузка...</Typography> : props.topProducts.length === 0 ? <Typography variant="body2" color="text.secondary">Нет данных.</Typography> : (
                  <Table size="small"><TableHead><TableRow><TableCell>Товар</TableCell><TableCell>Отдел</TableCell><TableCell>Кол-во</TableCell><TableCell>Прибыль</TableCell></TableRow></TableHead><TableBody>{props.topProducts.map((item) => (<TableRow key={`top-${item.id}-${item.groupId ?? "none"}`}><TableCell>{getProductTitleById(item.id)}</TableCell><TableCell>{item.groupTitle ?? "-"}</TableCell><TableCell>{item.count}</TableCell><TableCell>{props.formatMoney(item.income - item.sumCost)}</TableCell></TableRow>))}</TableBody></Table>
                )}</CardContent></Card>
              </Grid>
              <Grid size={{ xs: 12, md: 6 }}>
                <Card variant="outlined"><CardContent><Typography variant="subtitle2" sx={{ mb: 1 }}>Убыточные</Typography>{props.topLoading ? <Typography variant="body2" color="text.secondary">Загрузка...</Typography> : props.antiTopProducts.length === 0 ? <Typography variant="body2" color="text.secondary">Нет данных.</Typography> : (
                  <Table size="small"><TableHead><TableRow><TableCell>Товар</TableCell><TableCell>Отдел</TableCell><TableCell>Кол-во</TableCell><TableCell>Прибыль</TableCell></TableRow></TableHead><TableBody>{props.antiTopProducts.map((item) => (<TableRow key={`anti-${item.id}-${item.groupId ?? "none"}`}><TableCell>{getProductTitleById(item.id)}</TableCell><TableCell>{item.groupTitle ?? "-"}</TableCell><TableCell>{item.count}</TableCell><TableCell>{props.formatMoney(item.income - item.sumCost)}</TableCell></TableRow>))}</TableBody></Table>
                )}</CardContent></Card>
              </Grid>
            </Grid>
          </Stack>
        )}
      </CardContent>
    </Card>
  );
}
