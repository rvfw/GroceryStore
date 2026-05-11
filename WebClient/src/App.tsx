import { useCallback, useEffect, useState } from "react";
import { AppBar, Alert, Box, Container, CssBaseline, Tab, Tabs, Toolbar, Typography } from "@mui/material";
import StorefrontIcon from "@mui/icons-material/Storefront";
import CategoryIcon from "@mui/icons-material/Category";
import AssessmentIcon from "@mui/icons-material/Assessment";
import PointOfSaleIcon from "@mui/icons-material/PointOfSale";
import { ProductsView } from "./features/products/ProductsView";
import { StoresView } from "./features/stores/StoresView";
import { OperationsView } from "./features/operations/OperationsView";
import { groceryApi } from "./api/groceryApi";
import { ApiError } from "./api/client";
import type { ProductDto, StoreDto } from "./types";

const ACTIVE_STORE_STORAGE_KEY = "grocery.activeStoreId";

function readActiveStoreIdFromStorage(): number | null {
  const value = localStorage.getItem(ACTIVE_STORE_STORAGE_KEY);
  if (!value) return null;
  const parsed = Number(value);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

export default function App() {
  const [tab, setTab] = useState(0);
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [activeStoreId, setActiveStoreId] = useState<number | null>(readActiveStoreIdFromStorage);
  const [activeStoreTitle, setActiveStoreTitle] = useState<string | null>(null);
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
    void loadProducts();
  }, []);

  useEffect(() => {
    if (!activeStoreId) return;

    const validateStore = async () => {
      try {
        const store = await groceryApi.getStoreById(activeStoreId);
        setActiveStoreTitle(store.title);
      } catch {
        setActiveStoreId(null);
        setActiveStoreTitle(null);
      }
    };

    void validateStore();
  }, []);

  const handleActiveStoreChange = useCallback((store: StoreDto | null) => {
    setActiveStoreId(store?.id ?? null);
    setActiveStoreTitle(store?.title ?? null);
  }, []);

  useEffect(() => {
    if (activeStoreId) {
      localStorage.setItem(ACTIVE_STORE_STORAGE_KEY, String(activeStoreId));
      return;
    }
    localStorage.removeItem(ACTIVE_STORE_STORAGE_KEY);
  }, [activeStoreId]);

  return (
    <>
      <CssBaseline />
      <Box sx={{ minHeight: "100vh", bgcolor: "grey.100" }}>
        <AppBar position="static">
          <Toolbar>
            <Typography variant="h6" sx={{ flexGrow: 1 }}>
              {activeStoreTitle ? `Панель управления магазином "${activeStoreTitle}"` : "Панель управления магазином"}
            </Typography>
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

          {tab === 0 && <ProductsView onProductsChanged={loadProducts} />}
          {tab === 1 && (
            <StoresView
              products={products}
              activeStoreId={activeStoreId}
              onActiveStoreChange={handleActiveStoreChange}
            />
          )}
          {tab === 2 && (
            <OperationsView
              mode="operations"
              activeStoreId={activeStoreId}
              activeStoreTitle={activeStoreTitle}
              products={products}
            />
          )}
          {tab === 3 && (
            <OperationsView
              mode="statistics"
              activeStoreId={activeStoreId}
              activeStoreTitle={activeStoreTitle}
              products={products}
            />
          )}
        </Container>
      </Box>
    </>
  );
}
