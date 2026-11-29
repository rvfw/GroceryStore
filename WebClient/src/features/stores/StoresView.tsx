import { useEffect, useState } from "react";
import { Alert, Grid, Stack, Typography } from "@mui/material";
import { createFilterOptions } from "@mui/material/Autocomplete";
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { GroupDto, ProductDto, StockItemDto, StoreDto, StoreRole } from "../../types";
import { StoreCreateCard } from "./components/StoreCreateCard";
import { StoreSelectCard } from "./components/StoreSelectCard";
import { GroupsCard } from "./components/GroupsCard";
import { InventoryCard } from "./components/InventoryCard";
import { StoreMembersCard } from "./components/StoreMembersCard";

interface StoresViewProps {
  products: ProductDto[];
  activeStoreId: number | null;
  onActiveStoreChange: (store: StoreDto | null) => void;
  role: StoreRole | null;
  onOwnerChanged: () => void;
}

export function StoresView({ products, activeStoreId, onActiveStoreChange, role, onOwnerChanged }: StoresViewProps) {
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
  const [warehouseVolumeMl, setWarehouseVolumeMl] = useState("");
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
  const normalizedWarehouseVolume = warehouseVolumeMl.trim();
  const storeTitleLengthOk = normalizedStoreTitle.length >= 4 && normalizedStoreTitle.length <= 255;
  const storeAddressLengthOk = normalizedStoreAddress.length >= 4 && normalizedStoreAddress.length <= 500;
  const innIsValid = /^\d{10}(\d{2})?$/.test(normalizedStoreInn);
  const phoneIsValid = normalizedStorePhone.length === 0 || /^\d{11}$/.test(normalizedStorePhone);
  const parseOptionalInt = (value: string): number | null => {
    const trimmedValue = value.trim();
    if (!trimmedValue) return null;
    const parsed = Number(trimmedValue);
    if (!Number.isFinite(parsed) || !Number.isInteger(parsed)) return NaN;
    return parsed;
  };
  const warehouseVolumeParsed = parseOptionalInt(normalizedWarehouseVolume);
  const warehouseVolumeIsValid =
    normalizedWarehouseVolume.length === 0 ||
    (!Number.isNaN(warehouseVolumeParsed) && warehouseVolumeParsed !== null && warehouseVolumeParsed >= 0 && warehouseVolumeParsed <= 1_000_000_000_000);
  const storeFormIsValid =
    storeTitleLengthOk &&
    storeAddressLengthOk &&
    innIsValid &&
    phoneIsValid &&
    warehouseVolumeIsValid;
  const normalizedGroupTitle = groupTitle.trim().toLowerCase();
  const groupTitleLengthOk = groupTitle.trim().length >= 4 && groupTitle.trim().length <= 255;
  const isDuplicateGroupTitle =
    normalizedGroupTitle.length > 0 &&
    groups.some((group) => group.title.trim().toLowerCase() === normalizedGroupTitle);

  const loadStores = async () => {
    const stores = await groceryApi.getStores();
    setKnownStores(stores);
  };

  useEffect(() => {
    void loadStores().catch((e: unknown) =>
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить список магазинов."),
    );
  }, []);

  useEffect(() => {
    if (!activeStoreId) {
      setGroups([]);
      setInventory([]);
      setSelectedStore(null);
      return;
    }

    void Promise.all([
      groceryApi.getStoreById(activeStoreId),
      groceryApi.getGroups(activeStoreId),
      groceryApi.getInventory(activeStoreId),
      groceryApi.getStores(),
    ])
      .then(([store, groupsResponse, inventoryResponse, stores]) => {
        setError(null);
        setKnownStores(stores);
        setSelectedStore(store);
        setGroups(groupsResponse);
        setInventory(inventoryResponse);
      })
      .catch((e: unknown) => {
        onActiveStoreChange(null);
        setSelectedStore(null);
        setGroups([]);
        setInventory([]);
        setError(e instanceof ApiError ? e.message : "Не удалось загрузить данные магазина.");
      });
  }, [activeStoreId, onActiveStoreChange]);

  const handleCreateStore = async () => {
    if (!normalizedStoreTitle || !normalizedStoreAddress || !normalizedStoreInn) {
      setError("Нужны название, адрес и ИНН магазина.");
      return;
    }
    if (!storeTitleLengthOk) {
      setError("Название магазина должно быть от 4 до 255 символов.");
      return;
    }
    if (!storeAddressLengthOk) {
      setError("Адрес магазина должен быть от 4 до 500 символов.");
      return;
    }
    if (!innIsValid) {
      setError("ИНН должен содержать 10 или 12 цифр.");
      return;
    }
    if (!phoneIsValid) {
      setError("Телефон должен содержать ровно 11 цифр (без +, пробелов и скобок).");
      return;
    }
    if (!warehouseVolumeIsValid) {
      setError("Объем склада должен быть целым числом от 0 до 1000000000000.");
      return;
    }

    try {
      setError(null);
      const created = await groceryApi.createStore({
        title: normalizedStoreTitle,
        address: normalizedStoreAddress,
        inn: normalizedStoreInn,
        phone: normalizedStorePhone || undefined,
        warehouseVolumeMl: warehouseVolumeParsed ?? undefined,
      });
      await loadStores();
      onActiveStoreChange(created);
      setStoreForm({ title: "", address: "", inn: "", phone: "" });
      setWarehouseVolumeMl("");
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
    if (!groupTitleLengthOk) {
      setError("Название отдела должно быть от 4 до 255 символов.");
      return;
    }
    if (isDuplicateGroupTitle) {
      setError("Отдел с таким названием уже существует в этом магазине.");
      return;
    }

    try {
      setError(null);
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

    try {
      setError(null);
      let groupId = inventoryForm.group?.id ?? null;
      const typedGroupTitle = inventoryForm.groupInput.trim();
      if (!groupId && typedGroupTitle) {
        if (typedGroupTitle.length < 4 || typedGroupTitle.length > 255) {
          setError("Название отдела должно быть от 4 до 255 символов.");
          return;
        }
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
          <StoreCreateCard
            title={storeForm.title}
            address={storeForm.address}
            inn={storeForm.inn}
            phone={storeForm.phone}
            warehouseVolumeMl={warehouseVolumeMl}
            titleError={storeForm.title.length > 0 && !storeTitleLengthOk}
            addressError={storeForm.address.length > 0 && !storeAddressLengthOk}
            innError={storeForm.inn.length > 0 && !innIsValid}
            phoneError={storeForm.phone.length > 0 && !phoneIsValid}
            warehouseVolumeError={warehouseVolumeMl.length > 0 && !warehouseVolumeIsValid}
            onTitleChange={(value) => setStoreForm((prev) => ({ ...prev, title: value }))}
            onAddressChange={(value) => setStoreForm((prev) => ({ ...prev, address: value }))}
            onInnChange={(value) => setStoreForm((prev) => ({ ...prev, inn: value }))}
            onPhoneChange={(value) => setStoreForm((prev) => ({ ...prev, phone: value }))}
            onWarehouseVolumeChange={setWarehouseVolumeMl}
            onCreate={handleCreateStore}
            canCreate={storeFormIsValid}
          />
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <StoreSelectCard
            knownStores={knownStores}
            selectedStore={selectedStore}
            onSelectStore={(store) => {
              setSelectedStore(store);
              onActiveStoreChange(store);
            }}
          />
        </Grid>
      </Grid>

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 4 }}>
          <GroupsCard
            canUseStoreScopedFeatures={canUseStoreScopedFeatures && role !== "Accountant"}
            readOnly={role === "Accountant"}
            groupTitle={groupTitle}
            isDuplicateGroupTitle={isDuplicateGroupTitle}
            isGroupTitleInvalid={groupTitle.length > 0 && !groupTitleLengthOk}
            groups={groups}
            onGroupTitleChange={setGroupTitle}
            onCreateGroup={handleCreateGroup}
          />
        </Grid>

        <Grid size={{ xs: 12, md: 8 }}>
          <InventoryCard
            canUseStoreScopedFeatures={canUseStoreScopedFeatures && role !== "Accountant"}
            products={products}
            groups={groups}
            inventory={inventory}
            warehouseVolumeMl={selectedStore?.warehouseVolumeMl ?? null}
            inventoryForm={inventoryForm}
            productFilterOptions={productFilterOptions}
            groupFilterOptions={groupFilterOptions}
            onInventoryFormChange={setInventoryForm}
            onCreateInventory={handleCreateInventory}
          />
        </Grid>
      </Grid>
      {activeStoreId && (role === "Owner" || role === "Admin") && (
        <StoreMembersCard storeId={activeStoreId} role={role} onOwnerChanged={() => { onOwnerChanged(); void loadStores(); }} />
      )}
    </Stack>
  );
}
