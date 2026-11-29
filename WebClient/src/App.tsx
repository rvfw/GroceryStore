import { useCallback, useEffect, useState } from "react";
import { AppBar, Alert, Box, Button, CircularProgress, Container, CssBaseline, Tab, Tabs, Toolbar, Typography } from "@mui/material";
import StorefrontIcon from "@mui/icons-material/Storefront";
import CategoryIcon from "@mui/icons-material/Category";
import AssessmentIcon from "@mui/icons-material/Assessment";
import PointOfSaleIcon from "@mui/icons-material/PointOfSale";
import { ProductsView } from "./features/products/ProductsView";
import { StoresView } from "./features/stores/StoresView";
import { OperationsView } from "./features/operations/OperationsView";
import { groceryApi } from "./api/groceryApi";
import { ApiError } from "./api/client";
import { AuthView } from "./features/auth/AuthView";
import type { ProductDto, StoreDto, StoreRole, UserDto } from "./types";

const ACTIVE_STORE_STORAGE_KEY = "grocery.activeStoreId";

function readActiveStoreIdFromStorage(): number | null {
  const value = localStorage.getItem(ACTIVE_STORE_STORAGE_KEY);
  if (!value) return null;
  const parsed = Number(value);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

export default function App() {
  const [user, setUser] = useState<UserDto | null | undefined>(undefined);
  const [tab, setTab] = useState(0);
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [activeStoreId, setActiveStoreId] = useState<number | null>(readActiveStoreIdFromStorage);
  const [activeStoreTitle, setActiveStoreTitle] = useState<string | null>(null);
  const [activeStoreRole, setActiveStoreRole] = useState<StoreRole | null>(null);
  const [globalError, setGlobalError] = useState<string | null>(null);

  const loadProducts = async () => {
    try {
      const list = await groceryApi.getProducts({ limit: 500 });
      setProducts(list);
      setGlobalError(null);
    } catch (e) {
      setGlobalError(e instanceof ApiError ? e.message : "Не удалось загрузить товары.");
    }
  };

  useEffect(() => {
    void groceryApi.me().then(setUser).catch(() => setUser(null));
  }, []);

  useEffect(() => {
    if (user) void loadProducts();
  }, [user]);

  useEffect(() => {
    if (!activeStoreId || !user) return;

    const validateStore = async () => {
      try {
        const [store, access] = await Promise.all([
          groceryApi.getStoreById(activeStoreId),
          groceryApi.getAccess(activeStoreId),
        ]);
        setActiveStoreTitle(store.title);
        setActiveStoreRole(access.role);
      } catch {
        setActiveStoreId(null);
        setActiveStoreTitle(null);
        setActiveStoreRole(null);
      }
    };

    void validateStore();
  }, [activeStoreId, user]);

  const handleActiveStoreChange = useCallback((store: StoreDto | null) => {
    if (activeStoreId !== (store?.id ?? null)) setActiveStoreRole(null);
    setActiveStoreId(store?.id ?? null);
    setActiveStoreTitle(store?.title ?? null);
  }, [activeStoreId]);

  const handleLogout = async () => {
    try {
      await groceryApi.logout();
      setUser(null);
      setActiveStoreId(null);
      setProducts([]);
    } catch (cause) {
      if (cause instanceof ApiError && cause.status === 401) {
        setUser(null);
        setActiveStoreId(null);
        return;
      }
      setGlobalError(cause instanceof ApiError ? cause.message : "Не удалось выйти.");
    }
  };

  useEffect(() => {
    if (activeStoreId) {
      localStorage.setItem(ACTIVE_STORE_STORAGE_KEY, String(activeStoreId));
      return;
    }
    localStorage.removeItem(ACTIVE_STORE_STORAGE_KEY);
  }, [activeStoreId]);

  if (user === undefined) return <Box sx={{ display: "grid", placeItems: "center", minHeight: "100vh" }}><CircularProgress /></Box>;
  if (user === null) return <AuthView onAuthenticated={(authenticated) => { setUser(authenticated); setActiveStoreId(null); }} />;

  const canManageStore = activeStoreRole === "Owner" || activeStoreRole === "Admin" || activeStoreRole === "Manager";
  const canManageCatalog = activeStoreRole === "Owner" || activeStoreRole === "Admin";

  return (
    <>
      <CssBaseline />
      <Box sx={{ minHeight: "100vh", bgcolor: "grey.100" }}>
        <AppBar position="static">
          <Toolbar>
            <Typography variant="h6" sx={{ flexGrow: 1 }}>
              {activeStoreTitle ? `Панель управления магазином "${activeStoreTitle}"` : "Панель управления магазином"}
            </Typography>
            <Typography sx={{ mr: 2 }}>{user.email}</Typography>
            <Button color="inherit" onClick={() => void handleLogout()}>Выйти</Button>
          </Toolbar>
        </AppBar>

        <Container maxWidth="xl" sx={{ py: 3 }}>
          {globalError && (
            <Alert sx={{ mb: 2 }} severity="warning">
              {globalError}
            </Alert>
          )}
          {!activeStoreId && tab !== 0 && (
            <Alert sx={{ mb: 2 }} severity="info">
              Сначала выберите магазин. Доступ к отделам, инвентарю и операциям закрыт, пока магазин не выбран.
            </Alert>
          )}
          <Tabs value={tab} onChange={(_, value: number) => setTab(value)} sx={{ mb: 2 }}>
            <Tab icon={<CategoryIcon />} iconPosition="start" label="Товары" />
            <Tab icon={<StorefrontIcon />} iconPosition="start" label="Магазины" />
            <Tab icon={<PointOfSaleIcon />} iconPosition="start" label="Операции" />
            <Tab icon={<AssessmentIcon />} iconPosition="start" label="Статистика" />
          </Tabs>

          {tab === 0 && <ProductsView onProductsChanged={loadProducts} canEdit={canManageCatalog} />}
          {tab === 1 && (
            <StoresView
              products={products}
              activeStoreId={activeStoreId}
              onActiveStoreChange={handleActiveStoreChange}
              role={activeStoreRole}
              onOwnerChanged={() => { setActiveStoreId(null); setActiveStoreTitle(null); setActiveStoreRole(null); }}
            />
          )}
          {tab === 2 && (
            <OperationsView
              mode="operations"
              activeStoreId={activeStoreId}
              activeStoreTitle={activeStoreTitle}
              products={products}
              canEdit={canManageStore}
            />
          )}
          {tab === 3 && (
            <OperationsView
              mode="statistics"
              activeStoreId={activeStoreId}
              activeStoreTitle={activeStoreTitle}
              products={products}
              canEdit={canManageStore}
            />
          )}
        </Container>
      </Box>
    </>
  );
}
