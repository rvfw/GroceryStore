import { Autocomplete, Button, Card, CardContent, Grid, Stack, TextField, Typography } from "@mui/material";
import type { GroupDto, ProductDto } from "../../../types";

interface ReceiptForm {
  product: ProductDto | null;
  date: string;
  quantity: string;
  cost: string;
  group: GroupDto | null;
  groupInput: string;
}

interface OperationsCreateSectionProps {
  disabled: boolean;
  products: ProductDto[];
  inventoryProducts: ProductDto[];
  groups: GroupDto[];
  saleGroupOptions: GroupDto[];
  lossGroupOptions: GroupDto[];
  saleForm: { product: ProductDto | null; group: GroupDto | null; groupInput: string; date: string; quantity: string; unitPrice: string };
  lossForm: { product: ProductDto | null; group: GroupDto | null; groupInput: string; date: string; quantity: string };
  receiptForm: ReceiptForm;
  receiptProductIsInInventory: boolean;
  productFilterOptions: (options: ProductDto[], state: { inputValue: string }) => ProductDto[];
  groupFilterOptions: (options: GroupDto[], state: { inputValue: string }) => GroupDto[];
  setSaleForm: (updater: (prev: { product: ProductDto | null; group: GroupDto | null; groupInput: string; date: string; quantity: string; unitPrice: string }) => { product: ProductDto | null; group: GroupDto | null; groupInput: string; date: string; quantity: string; unitPrice: string }) => void;
  setLossForm: (updater: (prev: { product: ProductDto | null; group: GroupDto | null; groupInput: string; date: string; quantity: string }) => { product: ProductDto | null; group: GroupDto | null; groupInput: string; date: string; quantity: string }) => void;
  setReceiptForm: (updater: (prev: ReceiptForm) => ReceiptForm) => void;
  onCreateReceipt: () => void;
  onCreateSale: () => void;
  onCreateLoss: () => void;
}

export function OperationsCreateSection(props: OperationsCreateSectionProps) {
  return (
    <Grid container spacing={2}>
      <Grid size={{ xs: 12, md: 4 }}>
        <Card>
          <CardContent>
            <Stack spacing={1.5}>
              <Typography variant="h6">Поступление за день</Typography>
              <Autocomplete
                forcePopupIcon={false}
                filterOptions={props.productFilterOptions}
                options={props.products}
                value={props.receiptForm.product}
                onChange={(_, value) => props.setReceiptForm((prev) => ({ ...prev, product: value, group: null, groupInput: "" }))}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={props.disabled}
                renderInput={(params) => <TextField {...params} size="small" label="Товар" helperText=" " />}
              />
              <Autocomplete
                freeSolo
                clearOnBlur={false}
                forcePopupIcon={false}
                filterOptions={props.groupFilterOptions}
                options={props.groups}
                value={props.receiptForm.group}
                inputValue={props.receiptForm.groupInput}
                onInputChange={(_, value, reason) => {
                  if (reason === "reset" && !value) return;
                  props.setReceiptForm((prev) => ({ ...prev, groupInput: value }));
                  if (
                    props.receiptForm.group &&
                    props.receiptForm.group.title.trim().toLowerCase() !== value.trim().toLowerCase()
                  ) {
                    props.setReceiptForm((prev) => ({ ...prev, group: null }));
                  }
                }}
                onChange={(_, value) =>
                  props.setReceiptForm((prev) => ({
                    ...prev,
                    group: typeof value === "string" ? null : value,
                    groupInput: typeof value === "string" ? value : (value?.title ?? prev.groupInput),
                  }))
                }
                getOptionLabel={(option) => (typeof option === "string" ? option : option.title)}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={props.disabled || !props.receiptForm.product}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Отдел"
                    helperText={
                      !props.receiptForm.product
                        ? "Сначала выберите товар."
                        : props.receiptForm.groupInput.trim() &&
                              !props.receiptForm.group &&
                              !props.groups.some((g) => g.title.trim().toLowerCase() === props.receiptForm.groupInput.trim().toLowerCase())
                            ? "Будет создан новый отдел."
                            : " "
                    }
                  />
                )}
              />
              <TextField
                size="small"
                type="date"
                label="Дата"
                slotProps={{ inputLabel: { shrink: true } }}
                disabled={props.disabled}
                value={props.receiptForm.date}
                onChange={(event) => props.setReceiptForm((prev) => ({ ...prev, date: event.target.value }))}
              />
              <TextField
                size="small"
                type="number"
                label="Количество"
                disabled={props.disabled}
                value={props.receiptForm.quantity}
                onChange={(event) => props.setReceiptForm((prev) => ({ ...prev, quantity: event.target.value }))}
              />
              <TextField
                size="small"
                type="number"
                label="Общая стоимость"
                disabled={props.disabled}
                value={props.receiptForm.cost}
                onChange={(event) => props.setReceiptForm((prev) => ({ ...prev, cost: event.target.value }))}
              />
              <Button variant="contained" onClick={props.onCreateReceipt} disabled={props.disabled}>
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
                filterOptions={props.productFilterOptions}
                options={props.inventoryProducts}
                value={props.saleForm.product}
                onChange={(_, value) => props.setSaleForm((prev) => ({ ...prev, product: value, group: null, groupInput: "" }))}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={props.disabled}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Товар"
                    helperText={!props.disabled && props.inventoryProducts.length === 0 ? "На складе нет доступных товаров." : " "}
                  />
                )}
              />
              <Autocomplete
                clearOnBlur={false}
                freeSolo
                forcePopupIcon={false}
                filterOptions={props.groupFilterOptions}
                options={props.saleGroupOptions}
                value={props.saleForm.group}
                inputValue={props.saleForm.groupInput}
                onInputChange={(_, value, reason) => {
                  if (reason === "reset" && !value) return;
                  props.setSaleForm((prev) => ({ ...prev, groupInput: value }));
                  if (
                    props.saleForm.group &&
                    props.saleForm.group.title.trim().toLowerCase() !== value.trim().toLowerCase()
                  ) {
                    props.setSaleForm((prev) => ({ ...prev, group: null }));
                  }
                }}
                onChange={(_, value) =>
                  props.setSaleForm((prev) => ({
                    ...prev,
                    group: typeof value === "string" ? null : value,
                    groupInput: typeof value === "string" ? value : (value?.title ?? prev.groupInput),
                  }))
                }
                getOptionLabel={(option) => (typeof option === "string" ? option : option.title)}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={props.disabled || !props.saleForm.product}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Отдел"
                    helperText={
                      !props.saleForm.product
                        ? "Сначала выберите товар."
                        : props.saleGroupOptions.length === 0
                          ? "Нет остатков по этому товару с указанным отделом."
                          : " "
                    }
                  />
                )}
              />
              <TextField
                size="small"
                type="date"
                label="Дата"
                slotProps={{ inputLabel: { shrink: true } }}
                disabled={props.disabled}
                value={props.saleForm.date}
                onChange={(event) => props.setSaleForm((prev) => ({ ...prev, date: event.target.value }))}
              />
              <TextField
                size="small"
                type="number"
                label="Количество"
                disabled={props.disabled}
                value={props.saleForm.quantity}
                onChange={(event) => props.setSaleForm((prev) => ({ ...prev, quantity: event.target.value }))}
              />
              <TextField
                size="small"
                type="number"
                label="Цена продажи за единицу"
                disabled={props.disabled}
                value={props.saleForm.unitPrice}
                onChange={(event) => props.setSaleForm((prev) => ({ ...prev, unitPrice: event.target.value }))}
              />
              <Button variant="contained" onClick={props.onCreateSale} disabled={props.disabled}>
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
                filterOptions={props.productFilterOptions}
                options={props.inventoryProducts}
                value={props.lossForm.product}
                onChange={(_, value) => props.setLossForm((prev) => ({ ...prev, product: value, group: null, groupInput: "" }))}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={props.disabled}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Товар"
                    helperText={!props.disabled && props.inventoryProducts.length === 0 ? "На складе нет доступных товаров." : " "}
                  />
                )}
              />
              <Autocomplete
                clearOnBlur={false}
                freeSolo
                forcePopupIcon={false}
                filterOptions={props.groupFilterOptions}
                options={props.lossGroupOptions}
                value={props.lossForm.group}
                inputValue={props.lossForm.groupInput}
                onInputChange={(_, value, reason) => {
                  if (reason === "reset" && !value) return;
                  props.setLossForm((prev) => ({ ...prev, groupInput: value }));
                  if (
                    props.lossForm.group &&
                    props.lossForm.group.title.trim().toLowerCase() !== value.trim().toLowerCase()
                  ) {
                    props.setLossForm((prev) => ({ ...prev, group: null }));
                  }
                }}
                onChange={(_, value) =>
                  props.setLossForm((prev) => ({
                    ...prev,
                    group: typeof value === "string" ? null : value,
                    groupInput: typeof value === "string" ? value : (value?.title ?? prev.groupInput),
                  }))
                }
                getOptionLabel={(option) => (typeof option === "string" ? option : option.title)}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                disabled={props.disabled || !props.lossForm.product}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Отдел"
                    helperText={
                      !props.lossForm.product
                        ? "Сначала выберите товар."
                        : props.lossGroupOptions.length === 0
                          ? "Нет остатков по этому товару с указанным отделом."
                          : " "
                    }
                  />
                )}
              />
              <TextField
                size="small"
                type="date"
                label="Дата"
                slotProps={{ inputLabel: { shrink: true } }}
                disabled={props.disabled}
                value={props.lossForm.date}
                onChange={(event) => props.setLossForm((prev) => ({ ...prev, date: event.target.value }))}
              />
              <TextField
                size="small"
                type="number"
                label="Количество"
                disabled={props.disabled}
                value={props.lossForm.quantity}
                onChange={(event) => props.setLossForm((prev) => ({ ...prev, quantity: event.target.value }))}
              />
              <Button variant="contained" onClick={props.onCreateLoss} disabled={props.disabled}>
                Зарегистрировать списание
              </Button>
            </Stack>
          </CardContent>
        </Card>
      </Grid>
    </Grid>
  );
}
