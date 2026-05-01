import { useEffect, useState } from "react";
import {
  Autocomplete,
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
import { createFilterOptions } from "@mui/material/Autocomplete";
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { GroupDto, ProductDto, StockItemDto, StoreDto } from "../../types";

interface StoresViewProps {
  products: ProductDto[];
  activeStoreId: number | null;
  onActiveStoreChange: (store: StoreDto | null) => void;
}

export function StoresView({ products, activeStoreId, onActiveStoreChange }: StoresViewProps) {
  const productFilterOptions = createFilterOptions<ProductDto>({
    matchFrom: "any",
    stringify: (option) => option.title,
    limit: 10,
  });
  const groupFilterOptions = createFilterOptions<GroupDto>({
    matchFrom: "any",
    stringify: (option) => option.title,
    limit: 10,
  });

  const [knownStores, setKnownStores] = useState<StoreDto[]>([]);
  const [storeLookupId, setStoreLookupId] = useState(activeStoreId ? String(activeStoreId) : "");
  const [selectedStore, setSelectedStore] = useState<StoreDto | null>(null);
  const [groups, setGroups] = useState<GroupDto[]>([]);
  const [inventory, setInventory] = useState<StockItemDto[]>([]);
  const [error, setError] = useState<string | null>(null);

  const [storeForm, setStoreForm] = useState({ title: "", address: "", inn: "", phone: "" });
  const [groupTitle, setGroupTitle] = useState("");
  const [inventoryForm, setInventoryForm] = useState({
    product: null as ProductDto | null,
    cost: "",
    count: "",
    group: null as GroupDto | null,
  });

  const canUseStoreScopedFeatures = activeStoreId !== null;
  const normalizedGroupTitle = groupTitle.trim().toLowerCase();
  const isDuplicateGroupTitle =
    normalizedGroupTitle.length > 0 &&
    groups.some((group) => group.title.trim().toLowerCase() === normalizedGroupTitle);

  const loadStores = async () => {
    const stores = await groceryApi.getStores();
    setKnownStores(stores);
  };

  useEffect(() => {
    if (activeStoreId) {
      setStoreLookupId(String(activeStoreId));
    }
  }, [activeStoreId]);

  useEffect(() => {
    const loadInitialStores = async () => {
      try {
        await loadStores();
      } catch (e) {
        setError(e instanceof ApiError ? e.message : "Не удалось загрузить список магазинов.");
      }
    };

    void loadInitialStores();
  }, []);

  useEffect(() => {
    if (!activeStoreId) {
      setGroups([]);
      setInventory([]);
      setSelectedStore(null);
      return;
    }

    const loadStoreContext = async () => {
      setError(null);
      try {
        const [store, groupsResponse, inventoryResponse] = await Promise.all([
          groceryApi.getStoreById(activeStoreId),
          groceryApi.getGroups(activeStoreId),
          groceryApi.getInventory(activeStoreId),
          loadStores(),
        ]);
        setSelectedStore(store);
        onActiveStoreChange(store);
        setGroups(groupsResponse);
        setInventory(inventoryResponse);
      } catch (e) {
        onActiveStoreChange(null);
        setSelectedStore(null);
        setGroups([]);
        setInventory([]);
        setError(e instanceof ApiError ? e.message : "Не удалось загрузить данные магазина.");
      }
    };

    void loadStoreContext();
  }, [activeStoreId, onActiveStoreChange]);

  const handleCreateStore = async () => {
    if (!storeForm.title || !storeForm.address || !storeForm.inn) {
      setError("Store title, address and INN are required.");
      return;
    }
    setError(null);
    try {
      const created = await groceryApi.createStore({
        title: storeForm.title,
        address: storeForm.address,
        inn: storeForm.inn,
        phone: storeForm.phone || undefined,
      });
      await loadStores();
      setStoreLookupId(String(created.id));
      onActiveStoreChange(created);
      setStoreForm({ title: "", address: "", inn: "", phone: "" });
      setSelectedStore(created);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось создать магазин.");
    }
  };

  const handleLoadStore = async () => {
    const id = Number(storeLookupId);
    if (!id) {
      setError("Сначала укажите ID магазина.");
      return;
    }
    setError(null);
    try {
      const store = await groceryApi.getStoreById(id);
      setSelectedStore(store);
      await loadStores();
      onActiveStoreChange(store);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить магазин.");
    }
  };

  const handleCreateGroup = async () => {
    if (!activeStoreId || !groupTitle.trim()) {
      setError("Нужны ID магазина и название отдела.");
      return;
    }
    if (isDuplicateGroupTitle) {
      setError("Отдел с таким названием уже существует в этом магазине.");
      return;
    }
    setError(null);
    try {
      await groceryApi.createGroup(activeStoreId, { title: groupTitle.trim() });
      setGroupTitle("");
      const list = await groceryApi.getGroups(activeStoreId);
      setGroups(list);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось создать отдел.");
    }
  };

  const handleLoadGroups = async () => {
    if (!activeStoreId) {
      setError("Сначала выберите магазин.");
      return;
    }
    setError(null);
    try {
      const list = await groceryApi.getGroups(activeStoreId);
      setGroups(list);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить отделы.");
    }
  };

  const handleCreateInventory = async () => {
    if (!activeStoreId || !inventoryForm.product || !inventoryForm.cost || !inventoryForm.count) {
      setError("Нужны магазин, товар, себестоимость и количество.");
      return;
    }
    setError(null);
    try {
      await groceryApi.createStockItem(activeStoreId, {
        productId: inventoryForm.product.id,
        cost: Number(inventoryForm.cost),
        count: Number(inventoryForm.count),
        groupId: inventoryForm.group?.id ?? null,
      });
      setInventoryForm({ product: null, cost: "", count: "", group: null });
      const items = await groceryApi.getInventory(activeStoreId);
      setInventory(items);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось добавить позицию в инвентарь.");
    }
  };

  const handleLoadInventory = async () => {
    if (!activeStoreId) {
      setError("Сначала выберите магазин.");
      return;
    }
    setError(null);
    try {
      const items = await groceryApi.getInventory(activeStoreId);
      setInventory(items);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить инвентарь.");
    }
  };

  return (
    <Stack spacing={2}>
      <Typography variant="h5">Магазины</Typography>
      {error && <Alert severity="error">{error}</Alert>}

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 6 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Создать магазин</Typography>
                <TextField
                  size="small"
                  label="Название"
                  value={storeForm.title}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, title: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="Адрес"
                  value={storeForm.address}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, address: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="ИНН"
                  value={storeForm.inn}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, inn: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="Телефон (необязательно)"
                  value={storeForm.phone}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, phone: event.target.value }))}
                />
                <Button variant="contained" onClick={handleCreateStore}>
                  Создать магазин
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Выбор магазина</Typography>
                <TextField
                  size="small"
                  label="ID магазина"
                  value={storeLookupId}
                  onChange={(event) => setStoreLookupId(event.target.value)}
                />
                <Button variant="outlined" onClick={handleLoadStore}>
                  Загрузить магазин по ID
                </Button>
                <Button
                  variant="text"
                  onClick={() =>
                    void loadStores().catch((e: unknown) =>
                      setError(e instanceof ApiError ? e.message : "Не удалось загрузить список магазинов."),
                    )
                  }
                >
                  Обновить список магазинов
                </Button>
                {knownStores.length > 0 && (
                  <>
                    <TextField
                      size="small"
                      select
                      label="Известные магазины"
                      value={storeLookupId}
                      onChange={(event) => {
                        const value = event.target.value;
                          setStoreLookupId(value);
                          const chosen = knownStores.find((store) => String(store.id) === value);
                          if (chosen) {
                            setSelectedStore(chosen);
                            onActiveStoreChange(chosen);
                          }
                        }}
                    >
                      {knownStores.map((store) => (
                        <MenuItem key={store.id} value={String(store.id)}>
                          #{store.id} - {store.title}
                        </MenuItem>
                      ))}
                    </TextField>
                    <Stack spacing={0.5}>
                      <Typography variant="body2">Список магазинов:</Typography>
                      {knownStores.map((store) => (
                        <Button
                          key={store.id}
                          variant={activeStoreId === store.id ? "contained" : "text"}
                          onClick={() => {
                            setStoreLookupId(String(store.id));
                            setSelectedStore(store);
                            onActiveStoreChange(store);
                          }}
                          sx={{ justifyContent: "flex-start" }}
                        >
                          #{store.id} {store.title}
                        </Button>
                      ))}
                    </Stack>
                  </>
                )}
                {knownStores.length === 0 && (
                  <Typography variant="body2" color="text.secondary">
                    Список магазинов пока пуст. Создайте магазин или загрузите по ID.
                  </Typography>
                )}
                {selectedStore && (
                  <Typography variant="body2">
                    Выбран: #{selectedStore.id} {selectedStore.title}, {selectedStore.address}
                  </Typography>
                )}
                {!selectedStore && activeStoreId && (
                  <Typography variant="body2">Выбран ID магазина: #{activeStoreId}</Typography>
                )}
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Отделы</Typography>
                <TextField
                  size="small"
                  label="Название отдела"
                  disabled={!canUseStoreScopedFeatures}
                  value={groupTitle}
                  error={isDuplicateGroupTitle}
                  helperText={isDuplicateGroupTitle ? "Отдел с таким названием уже существует." : " "}
                  onChange={(event) => setGroupTitle(event.target.value)}
                />
                <Button
                  variant="outlined"
                  onClick={handleCreateGroup}
                  disabled={!canUseStoreScopedFeatures || !groupTitle.trim() || isDuplicateGroupTitle}
                >
                  Добавить отдел
                </Button>
                <Button variant="text" onClick={handleLoadGroups} disabled={!canUseStoreScopedFeatures}>
                  Обновить отделы
                </Button>
                {!canUseStoreScopedFeatures && (
                  <Alert severity="info">Выберите магазин, чтобы работать с отделами.</Alert>
                )}
                {groups.map((group) => (
                  <Typography key={group.id} variant="body2">
                    #{group.id} {group.title}
                  </Typography>
                ))}
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 8 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Инвентарь</Typography>
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 6 }}>
                    <Autocomplete
                      forcePopupIcon={false}
                      filterOptions={productFilterOptions}
                      options={products}
                      value={inventoryForm.product}
                      onChange={(_, value) => setInventoryForm((prev) => ({ ...prev, product: value }))}
                      getOptionLabel={(option) => option.title}
                      isOptionEqualToValue={(option, value) => option.id === value.id}
                      disabled={!canUseStoreScopedFeatures}
                      renderInput={(params) => <TextField {...params} size="small" fullWidth label="Товар" />}
                    />
                  </Grid>
                  <Grid size={{ xs: 12, md: 3 }}>
                    <TextField
                      size="small"
                      fullWidth
                      type="number"
                      label="Себестоимость"
                      disabled={!canUseStoreScopedFeatures}
                      value={inventoryForm.cost}
                      onChange={(event) => setInventoryForm((prev) => ({ ...prev, cost: event.target.value }))}
                    />
                  </Grid>
                  <Grid size={{ xs: 12, md: 3 }}>
                    <TextField
                      size="small"
                      fullWidth
                      type="number"
                      label="Количество"
                      disabled={!canUseStoreScopedFeatures}
                      value={inventoryForm.count}
                      onChange={(event) => setInventoryForm((prev) => ({ ...prev, count: event.target.value }))}
                    />
                  </Grid>
                </Grid>
                <Autocomplete
                  forcePopupIcon={false}
                  filterOptions={groupFilterOptions}
                  options={groups}
                  value={inventoryForm.group}
                  onChange={(_, value) => setInventoryForm((prev) => ({ ...prev, group: value }))}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={!canUseStoreScopedFeatures}
                  renderInput={(params) => (
                    <TextField {...params} size="small" label="Отдел (необязательно)" />
                  )}
                />
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 6 }}>
                    <Button
                      fullWidth
                      variant="outlined"
                      onClick={handleCreateInventory}
                      disabled={!canUseStoreScopedFeatures}
                    >
                      Добавить позицию
                    </Button>
                  </Grid>
                  <Grid size={{ xs: 12, md: 6 }}>
                    <Button
                      fullWidth
                      variant="text"
                      onClick={handleLoadInventory}
                      disabled={!canUseStoreScopedFeatures}
                    >
                      Обновить инвентарь
                    </Button>
                  </Grid>
                </Grid>
                {!canUseStoreScopedFeatures && (
                  <Alert severity="info">Выберите магазин, чтобы работать с инвентарем.</Alert>
                )}

                <Table size="small">
                  <TableHead>
                    <TableRow>
                      <TableCell>Товар</TableCell>
                      <TableCell>Себестоимость</TableCell>
                      <TableCell>Количество</TableCell>
                      <TableCell>Отдел</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {inventory.map((item) => (
                      <TableRow key={item.id}>
                        <TableCell>
                          {item.product.title}
                        </TableCell>
                        <TableCell>{item.cost}</TableCell>
                        <TableCell>{item.count}</TableCell>
                        <TableCell>{item.groupTitle ?? item.groupId ?? "-"}</TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Stack>
  );
}
