import { useEffect, useState } from "react";
import { Autocomplete, Alert, Button, Card, CardContent, Grid, Stack, Table, TableBody, TableCell, TableHead, TableRow, TextField, Typography } from "@mui/material";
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
    groupInput: "",
  });

  const canUseStoreScopedFeatures = activeStoreId !== null;
  const normalizedStoreTitle = storeForm.title.trim();
  const normalizedStoreAddress = storeForm.address.trim();
  const normalizedStoreInn = storeForm.inn.trim();
  const normalizedStorePhone = storeForm.phone.trim();
  const innIsValid = /^\d{10}(\d{2})?$/.test(normalizedStoreInn);
  const phoneIsValid = normalizedStorePhone.length === 0 || /^\+?[0-9()\-\s]{6,20}$/.test(normalizedStorePhone);
  const storeFormIsValid =
    normalizedStoreTitle.length > 0 &&
    normalizedStoreAddress.length > 0 &&
    innIsValid &&
    phoneIsValid;

  const normalizedGroupTitle = groupTitle.trim().toLowerCase();
  const isDuplicateGroupTitle =
    normalizedGroupTitle.length > 0 &&
    groups.some((group) => group.title.trim().toLowerCase() === normalizedGroupTitle);

  const loadStores = async () => {
    const stores = await groceryApi.getStores();
    setKnownStores(stores);
  };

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
        const [store, groupsResponse, inventoryResponse, stores] = await Promise.all([
          groceryApi.getStoreById(activeStoreId),
          groceryApi.getGroups(activeStoreId),
          groceryApi.getInventory(activeStoreId),
          groceryApi.getStores(),
        ]);
        setKnownStores(stores);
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
    if (!normalizedStoreTitle || !normalizedStoreAddress || !normalizedStoreInn) {
      setError("Нужны название, адрес и ИНН магазина.");
      return;
    }
    if (!innIsValid) {
      setError("ИНН должен содержать 10 или 12 цифр.");
      return;
    }
    if (!phoneIsValid) {
      setError("Телефон содержит недопустимые символы.");
      return;
    }

    setError(null);
    try {
      const created = await groceryApi.createStore({
        title: normalizedStoreTitle,
        address: normalizedStoreAddress,
        inn: normalizedStoreInn,
        phone: normalizedStorePhone || undefined,
      });
      await loadStores();
      onActiveStoreChange(created);
      setStoreForm({ title: "", address: "", inn: "", phone: "" });
      setSelectedStore(created);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось создать магазин.");
    }
  };

  const handleCreateGroup = async () => {
    if (!activeStoreId || !groupTitle.trim()) {
      setError("Нужны выбранный магазин и название отдела.");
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

  const handleCreateInventory = async () => {
    if (!activeStoreId || !inventoryForm.product || !inventoryForm.cost || !inventoryForm.count) {
      setError("Нужны магазин, товар, себестоимость и количество.");
      return;
    }
    const numericCost = Number(inventoryForm.cost);
    const numericCount = Number(inventoryForm.count);
    if (!Number.isFinite(numericCost) || numericCost <= 0) {
      setError("Себестоимость должна быть больше 0.");
      return;
    }
    if (!Number.isFinite(numericCount) || numericCount <= 0 || !Number.isInteger(numericCount)) {
      setError("Количество должно быть целым числом больше 0.");
      return;
    }

    setError(null);
    try {
      let groupId = inventoryForm.group?.id ?? null;
      const typedGroupTitle = inventoryForm.groupInput.trim();
      if (!groupId && typedGroupTitle) {
        const existing = groups.find((group) => group.title.trim().toLowerCase() === typedGroupTitle.toLowerCase());
        if (existing) {
          groupId = existing.id;
        } else {
          const createdGroup = await groceryApi.createGroup(activeStoreId, { title: typedGroupTitle });
          groupId = createdGroup.id;
          setGroups((prev) => [...prev, createdGroup]);
        }
      }

      await groceryApi.createStockItem(activeStoreId, {
        productId: inventoryForm.product.id,
        cost: numericCost,
        count: numericCount,
        groupId,
      });
      setInventoryForm({ product: null, cost: "", count: "", group: null, groupInput: "" });
      const items = await groceryApi.getInventory(activeStoreId);
      setInventory(items);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось добавить позицию в инвентарь.");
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
                  error={!normalizedStoreTitle && storeForm.title.length > 0}
                  helperText={!normalizedStoreTitle && storeForm.title.length > 0 ? "Введите название магазина." : " "}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, title: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="Адрес"
                  value={storeForm.address}
                  error={!normalizedStoreAddress && storeForm.address.length > 0}
                  helperText={!normalizedStoreAddress && storeForm.address.length > 0 ? "Введите адрес магазина." : " "}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, address: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="ИНН"
                  value={storeForm.inn}
                  error={storeForm.inn.length > 0 && !innIsValid}
                  helperText={storeForm.inn.length > 0 && !innIsValid ? "ИНН: 10 или 12 цифр." : " "}
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, inn: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="Телефон (необязательно)"
                  value={storeForm.phone}
                  error={storeForm.phone.length > 0 && !phoneIsValid}
                  helperText={
                    storeForm.phone.length > 0 && !phoneIsValid ? "Допустимы цифры, +, пробелы, скобки, дефисы." : " "
                  }
                  onChange={(event) => setStoreForm((prev) => ({ ...prev, phone: event.target.value }))}
                />
                <Button variant="contained" onClick={handleCreateStore} disabled={!storeFormIsValid}>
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
                {knownStores.length > 0 && (
                  <Autocomplete
                    forcePopupIcon={false}
                    size="small"
                    options={knownStores}
                    value={selectedStore}
                    onChange={(_, value) => {
                      setSelectedStore(value);
                      onActiveStoreChange(value);
                    }}
                    filterOptions={(options, state) =>
                      options
                        .filter((store) =>
                          store.title.toLowerCase().includes(state.inputValue.trim().toLowerCase()),
                        )
                        .slice(0, 10)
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
                  </Typography>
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
                {!canUseStoreScopedFeatures && (
                  <Alert severity="info">Выберите магазин, чтобы работать с отделами.</Alert>
                )}
                {groups.map((group) => (
                  <Typography key={group.id} variant="body2">
                    {group.title}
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
                  freeSolo
                  clearOnBlur={false}
                  forcePopupIcon={false}
                  filterOptions={groupFilterOptions}
                  options={groups}
                  value={inventoryForm.group}
                  inputValue={inventoryForm.groupInput}
                  onInputChange={(_, value, reason) => {
                    if (reason === "reset" && !value) return;
                    setInventoryForm((prev) => ({ ...prev, groupInput: value }));
                    if (inventoryForm.group && inventoryForm.group.title.trim().toLowerCase() !== value.trim().toLowerCase()) {
                      setInventoryForm((prev) => ({ ...prev, group: null }));
                    }
                  }}
                  onChange={(_, value) =>
                    setInventoryForm((prev) => ({
                      ...prev,
                      group: typeof value === "string" ? null : value,
                      groupInput: typeof value === "string" ? value : (value?.title ?? prev.groupInput),
                    }))
                  }
                  getOptionLabel={(option) => (typeof option === "string" ? option : option.title)}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  disabled={!canUseStoreScopedFeatures}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Отдел (необязательно)"
                      helperText={
                        inventoryForm.groupInput.trim() &&
                        !inventoryForm.group &&
                        !groups.some((g) => g.title.trim().toLowerCase() === inventoryForm.groupInput.trim().toLowerCase())
                          ? "Будет создан новый отдел."
                          : " "
                      }
                    />
                  )}
                />
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 12 }}>
                    <Button
                      fullWidth
                      variant="outlined"
                      onClick={handleCreateInventory}
                      disabled={!canUseStoreScopedFeatures}
                    >
                      Добавить позицию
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
                        <TableCell>{item.product.title}</TableCell>
                        <TableCell>{item.cost}</TableCell>
                        <TableCell>{item.count}</TableCell>
                        <TableCell>{item.groupTitle ?? "-"}</TableCell>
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
