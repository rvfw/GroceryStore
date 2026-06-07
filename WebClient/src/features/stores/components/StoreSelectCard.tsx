import { Autocomplete, Card, CardContent, Stack, TextField, Typography } from "@mui/material";
import type { StoreDto } from "../../../types";

interface StoreSelectCardProps {
  knownStores: StoreDto[];
  selectedStore: StoreDto | null;
  onSelectStore: (store: StoreDto | null) => void;
}

export function StoreSelectCard({ knownStores, selectedStore, onSelectStore }: StoreSelectCardProps) {
  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Выбор магазина</Typography>
          {knownStores.length > 0 && (
            <Autocomplete
              forcePopupIcon={false}
              size="small"
              options={knownStores}
              value={selectedStore}
              onChange={(_, value) => onSelectStore(value)}
              filterOptions={(options, state) =>
                options.filter((store) => store.title.toLowerCase().includes(state.inputValue.trim().toLowerCase())).slice(0, 10)
              }
              getOptionLabel={(option) => option.title}
              isOptionEqualToValue={(option, value) => option.id === value.id}
              renderInput={(params) => <TextField {...params} label="Поиск магазина по названию" />}
            />
          )}
          {knownStores.length === 0 && (
            <Typography variant="body2" color="text.secondary">
              Список магазинов пока пуст. Создайте магазин.
            </Typography>
          )}
          {selectedStore && (
            <Typography variant="body2">
              Выбран: {selectedStore.title}, {selectedStore.address}
              {selectedStore.warehouseVolumeMl !== undefined && selectedStore.warehouseVolumeMl !== null
                ? `, склад ${selectedStore.warehouseVolumeMl.toLocaleString("ru-RU")} мл`
                : ""}
            </Typography>
          )}
        </Stack>
      </CardContent>
    </Card>
  );
}
