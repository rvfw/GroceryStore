import { Alert, Button, Card, CardContent, Grid, Stack, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TextField, Typography } from "@mui/material";
import type { AutomaticOrderDto, DailyLossDto } from "../../../types";

interface AutomaticOrdersForm {
  asOf: string;
  analysisDays: string;
  coverageDays: string;
}

interface WarehouseActionsSectionProps {
  disabled: boolean;
  canWriteOff: boolean;
  expiredLossesDate: string;
  expiredLosses: DailyLossDto[];
  expiredLossesLoading: boolean;
  onExpiredLossesDateChange: (value: string) => void;
  onWriteOffExpiredStock: () => void;
  automaticOrdersForm: AutomaticOrdersForm;
  automaticOrders: AutomaticOrderDto[];
  automaticOrdersLoading: boolean;
  automaticOrdersRequested: boolean;
  onAutomaticOrdersFormChange: (updater: (prev: AutomaticOrdersForm) => AutomaticOrdersForm) => void;
  onLoadAutomaticOrders: () => void;
}

export function WarehouseActionsSection(props: WarehouseActionsSectionProps) {
  return (
    <Grid container spacing={2}>
      {props.canWriteOff && <Grid size={{ xs: 12, md: 6 }}>
        <Card>
          <CardContent>
            <Stack spacing={1.5}>
              <Typography variant="h6">Списание просрочки</Typography>
              <TextField
                size="small"
                type="date"
                label="Дата списания"
                slotProps={{ inputLabel: { shrink: true } }}
                disabled={props.disabled}
                value={props.expiredLossesDate}
                onChange={(event) => props.onExpiredLossesDateChange(event.target.value)}
              />
              <Button variant="outlined" onClick={props.onWriteOffExpiredStock} disabled={props.disabled}>
                Списать просроченные товары
              </Button>
              {props.expiredLossesLoading ? (
                <Typography variant="body2" color="text.secondary">
                  Загрузка...
                </Typography>
              ) : props.expiredLosses.length === 0 ? (
                <Alert severity="info">Просроченные партии не найдены.</Alert>
              ) : (
                <Table size="small">
                  <TableHead>
                    <TableRow>
                      <TableCell>Товар</TableCell>
                      <TableCell>Отдел</TableCell>
                      <TableCell>Количество</TableCell>
                      <TableCell>Себестоимость</TableCell>
                      <TableCell>Дата</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {props.expiredLosses.map((loss) => (
                      <TableRow key={loss.id}>
                        <TableCell>{loss.product.title}</TableCell>
                        <TableCell>{loss.groupTitle ?? "-"}</TableCell>
                        <TableCell>{loss.quantity}</TableCell>
                        <TableCell>{loss.unitCost.toLocaleString("ru-RU", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}</TableCell>
                        <TableCell>{loss.date}</TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              )}
            </Stack>
          </CardContent>
        </Card>
      </Grid>}

      <Grid size={{ xs: 12, md: props.canWriteOff ? 6 : 12 }}>
        <Card>
          <CardContent>
            <Stack spacing={1.5}>
              <Typography variant="h6">Автозаказ</Typography>
              <Grid container spacing={1}>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    size="small"
                    type="date"
                    fullWidth
                    label="На дату"
                    slotProps={{ inputLabel: { shrink: true } }}
                    disabled={props.disabled}
                    value={props.automaticOrdersForm.asOf}
                    onChange={(event) =>
                      props.onAutomaticOrdersFormChange((prev) => ({ ...prev, asOf: event.target.value }))
                    }
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    size="small"
                    type="number"
                    fullWidth
                    label="Анализ, дней"
                    disabled={props.disabled}
                    value={props.automaticOrdersForm.analysisDays}
                    onChange={(event) =>
                      props.onAutomaticOrdersFormChange((prev) => ({ ...prev, analysisDays: event.target.value }))
                    }
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    size="small"
                    type="number"
                    fullWidth
                    label="Покрытие, дней"
                    disabled={props.disabled}
                    value={props.automaticOrdersForm.coverageDays}
                    onChange={(event) =>
                      props.onAutomaticOrdersFormChange((prev) => ({ ...prev, coverageDays: event.target.value }))
                    }
                  />
                </Grid>
              </Grid>
              <Button variant="outlined" onClick={props.onLoadAutomaticOrders} disabled={props.disabled}>
                Рассчитать автозаказ
              </Button>
              {props.automaticOrdersLoading ? (
                <Typography variant="body2" color="text.secondary">
                  Загрузка...
                </Typography>
              ) : !props.automaticOrdersRequested ? (
                <Alert severity="info">Укажите параметры и нажмите «Рассчитать автозаказ».</Alert>
              ) : props.automaticOrders.length === 0 ? (
                <Alert severity="info">Товары для автозаказа не найдены.</Alert>
              ) : (
                <TableContainer>
                  <Table size="small">
                    <TableHead>
                      <TableRow>
                        <TableCell>Товар</TableCell>
                        <TableCell>Отдел</TableCell>
                        <TableCell>Текущий</TableCell>
                        <TableCell>Цель</TableCell>
                        <TableCell>Заказ</TableCell>
                        <TableCell>Средн./день</TableCell>
                        <TableCell>Срок</TableCell>
                        <TableCell>Объем</TableCell>
                      </TableRow>
                    </TableHead>
                    <TableBody>
                      {props.automaticOrders.map((order) => (
                        <TableRow key={`${order.product.id}-${order.groupId ?? "none"}`}>
                          <TableCell>{order.product.title}</TableCell>
                          <TableCell>{order.groupTitle ?? "-"}</TableCell>
                          <TableCell>{order.currentQuantity}</TableCell>
                          <TableCell>{order.targetQuantity}</TableCell>
                          <TableCell>{order.suggestedQuantity}</TableCell>
                          <TableCell>{order.averageDailySales.toLocaleString("ru-RU", { maximumFractionDigits: 2 })}</TableCell>
                          <TableCell>{order.shelfLifeDays ?? "-"}</TableCell>
                          <TableCell>{order.plannedVolumeMl.toLocaleString("ru-RU")} мл</TableCell>
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                </TableContainer>
              )}
            </Stack>
          </CardContent>
        </Card>
      </Grid>
    </Grid>
  );
}
