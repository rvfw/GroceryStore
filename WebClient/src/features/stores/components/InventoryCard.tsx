import { Autocomplete, Alert, Button, Card, CardContent, Grid, LinearProgress, Stack, Table, TableBody, TableCell, TableHead, TableRow, TextField, Typography } from "@mui/material";
import type { GroupDto, ProductDto, StockItemDto } from "../../../types";

interface InventoryFormModel {
  product: ProductDto | null;
  cost: string;
  count: string;
  group: GroupDto | null;
  groupInput: string;
}

interface InventoryCardProps {
  canUseStoreScopedFeatures: boolean;
  products: ProductDto[];
  groups: GroupDto[];
  inventory: StockItemDto[];
  warehouseVolumeMl?: number | null;
  inventoryForm: InventoryFormModel;
  productFilterOptions: (options: ProductDto[], state: { inputValue: string }) => ProductDto[];
  groupFilterOptions: (options: GroupDto[], state: { inputValue: string }) => GroupDto[];
  onInventoryFormChange: (next: InventoryFormModel) => void;
  onCreateInventory: () => void;
}

export function InventoryCard(props: InventoryCardProps) {
  const form = props.inventoryForm;
  const usedVolumeMl = props.inventory.reduce((sum, item) => sum + item.count * (item.product.volumeMl ?? item.product.weightG ?? 1), 0);
  const capacity = props.warehouseVolumeMl ?? null;
  const remainingVolumeMl = capacity === null ? null : Math.max(capacity - usedVolumeMl, 0);
  const utilization = capacity && capacity > 0 ? Math.min((usedVolumeMl / capacity) * 100, 100) : 0;

  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Инвентарь</Typography>
          {capacity !== null ? (
            <Stack spacing={0.75}>
              <Stack direction="row" justifyContent="space-between" alignItems="center">
                <Typography variant="body2" color="text.secondary">
                  Занято склада
                </Typography>
                <Typography variant="body2">
                  {usedVolumeMl.toLocaleString("ru-RU")} / {capacity.toLocaleString("ru-RU")} мл
                </Typography>
              </Stack>
              <LinearProgress variant="determinate" value={utilization} sx={{ height: 8, borderRadius: 999 }} />
              <Typography variant="caption" color="text.secondary">
                {remainingVolumeMl !== null ? `Свободно ${remainingVolumeMl.toLocaleString("ru-RU")} мл` : ""}
              </Typography>
            </Stack>
          ) : (
            <Alert severity="info">Для магазина не задан объем склада.</Alert>
          )}
          <Grid container spacing={1}>
            <Grid size={{ xs: 12, md: 4 }}>
              <Autocomplete
                forcePopupIcon={false}
                filterOptions={props.productFilterOptions}
                options={props.products}
                value={form.product}
                onChange={(_, value) => props.onInventoryFormChange({ ...form, product: value })}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={!props.canUseStoreScopedFeatures}
                renderInput={(params) => <TextField {...params} size="small" fullWidth label="Товар" />}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 4 }}>
              <Autocomplete
                freeSolo
                clearOnBlur={false}
                forcePopupIcon={false}
                filterOptions={props.groupFilterOptions}
                options={props.groups}
                value={form.group}
                inputValue={form.groupInput}
                onInputChange={(_, value, reason) => {
                  if (reason === "reset" && !value) return;
                  props.onInventoryFormChange({
                    ...form,
                    groupInput: value,
                    group: form.group && form.group.title.trim().toLowerCase() === value.trim().toLowerCase() ? form.group : null,
                  });
                }}
                onChange={(_, value) =>
                  props.onInventoryFormChange({
                    ...form,
                    group: typeof value === "string" ? null : value,
                    groupInput: typeof value === "string" ? value : (value?.title ?? form.groupInput),
                  })
                }
                getOptionLabel={(option) => (typeof option === "string" ? option : option.title)}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={!props.canUseStoreScopedFeatures}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    fullWidth
                    label="Отдел (необязательно)"
                    helperText={
                      form.groupInput.trim() &&
                      !form.group &&
                      !props.groups.some((g) => g.title.trim().toLowerCase() === form.groupInput.trim().toLowerCase())
                        ? "Будет создан новый отдел."
                        : " "
                    }
                  />
                )}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 2 }}>
              <TextField
                size="small"
                fullWidth
                type="number"
                label="Себестоимость"
                disabled={!props.canUseStoreScopedFeatures}
                value={form.cost}
                onChange={(event) => props.onInventoryFormChange({ ...form, cost: event.target.value })}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 2 }}>
              <TextField
                size="small"
                fullWidth
                type="number"
                label="Количество"
                disabled={!props.canUseStoreScopedFeatures}
                value={form.count}
                onChange={(event) => props.onInventoryFormChange({ ...form, count: event.target.value })}
              />
            </Grid>
          </Grid>
          <Grid container spacing={1}>
            <Grid size={{ xs: 12, md: 12 }}>
              <Button fullWidth variant="outlined" onClick={props.onCreateInventory} disabled={!props.canUseStoreScopedFeatures}>
                Добавить позицию
              </Button>
            </Grid>
          </Grid>
          {!props.canUseStoreScopedFeatures && <Alert severity="info">Выберите магазин, чтобы работать с инвентарем.</Alert>}

          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Товар</TableCell>
                <TableCell>Себестоимость</TableCell>
                <TableCell>Количество</TableCell>
                <TableCell>Отдел</TableCell>
                <TableCell>Срок годности, дн.</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {props.inventory.map((item) => (
                <TableRow key={item.id}>
                  <TableCell>{item.product.title}</TableCell>
                  <TableCell>{item.cost}</TableCell>
                  <TableCell>{item.count}</TableCell>
                  <TableCell>{item.groupTitle ?? "-"}</TableCell>
                  <TableCell>{item.product.shelfLifeDays ?? "-"}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </Stack>
      </CardContent>
    </Card>
  );
}
