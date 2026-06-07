import { Button, Card, CardContent, Stack, TextField, Typography } from "@mui/material";

interface StoreCreateCardProps {
  title: string;
  address: string;
  inn: string;
  phone: string;
  warehouseVolumeMl: string;
  titleError: boolean;
  addressError: boolean;
  innError: boolean;
  phoneError: boolean;
  warehouseVolumeError: boolean;
  onTitleChange: (value: string) => void;
  onAddressChange: (value: string) => void;
  onInnChange: (value: string) => void;
  onPhoneChange: (value: string) => void;
  onWarehouseVolumeChange: (value: string) => void;
  onCreate: () => void;
  canCreate: boolean;
}

export function StoreCreateCard(props: StoreCreateCardProps) {
  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Создать магазин</Typography>
          <TextField
            size="small"
            label="Название"
            value={props.title}
            error={props.titleError}
            helperText={props.titleError ? "Минимум 4 символа (максимум 255)." : " "}
            onChange={(event) => props.onTitleChange(event.target.value)}
          />
          <TextField
            size="small"
            label="Адрес"
            value={props.address}
            error={props.addressError}
            helperText={props.addressError ? "Минимум 4 символа (максимум 500)." : " "}
            onChange={(event) => props.onAddressChange(event.target.value)}
          />
          <TextField
            size="small"
            label="ИНН"
            value={props.inn}
            error={props.innError}
            helperText={props.innError ? "ИНН: 10 или 12 цифр." : " "}
            onChange={(event) => props.onInnChange(event.target.value)}
          />
          <TextField
            size="small"
            label="Телефон (необязательно)"
            value={props.phone}
            error={props.phoneError}
            helperText={props.phoneError ? "Введите 11 цифр (например: 89261234567)." : " "}
            onChange={(event) => props.onPhoneChange(event.target.value)}
          />
          <TextField
            size="small"
            label="Объем склада, мл (необязательно)"
            type="number"
            value={props.warehouseVolumeMl}
            error={props.warehouseVolumeError}
            helperText={props.warehouseVolumeError ? "Целое число от 0 до 1000000000000." : " "}
            onChange={(event) => props.onWarehouseVolumeChange(event.target.value)}
          />
          <Button variant="contained" onClick={props.onCreate} disabled={!props.canCreate}>
            Создать магазин
          </Button>
        </Stack>
      </CardContent>
    </Card>
  );
}
