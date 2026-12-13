import { useState } from "react";
import { Card, CardContent, List, ListItemButton, ListItemText, Stack, TextField, Typography } from "@mui/material";
import type { StoreDto } from "../../../types";

interface StoreSelectCardProps {
  knownStores: StoreDto[];
  selectedStore: StoreDto | null;
  onSelectStore: (store: StoreDto | null) => void;
}

export function StoreSelectCard({ knownStores, selectedStore, onSelectStore }: StoreSelectCardProps) {
  const [query, setQuery] = useState("");
  const normalizedQuery = query.trim().toLocaleLowerCase("ru");
  const visibleStores = knownStores.filter((store) => store.title.toLocaleLowerCase("ru").includes(normalizedQuery));

  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Выбор магазина</Typography>
          <TextField
            size="small"
            fullWidth
            label="Поиск магазина по названию"
            value={query}
            onChange={(event) => setQuery(event.target.value)}
          />
          {knownStores.length === 0 ? (
            <Typography variant="body2" color="text.secondary">Список магазинов пока пуст. Создайте магазин.</Typography>
          ) : visibleStores.length === 0 ? (
            <Typography variant="body2" color="text.secondary">Магазины с таким названием не найдены.</Typography>
          ) : (
            <List dense aria-label="Доступные магазины" sx={{ maxHeight: 320, overflowY: "auto", p: 0 }}>
              {visibleStores.map((store) => (
                <ListItemButton
                  key={store.id}
                  selected={store.id === selectedStore?.id}
                  onClick={() => onSelectStore(store)}
                  sx={{ borderRadius: 1 }}
                >
                  <ListItemText primary={store.title} secondary={store.address} />
                </ListItemButton>
              ))}
            </List>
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
