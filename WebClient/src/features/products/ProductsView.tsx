import { useEffect, useMemo, useState } from "react";
import {
  Alert,
  Autocomplete,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  Grid,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TablePagination,
  TableRow,
  TextField,
  Typography,
} from "@mui/material";
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { CategoryDto, GradeDto, ProducerDto, ProductDto } from "../../types";
import { DictionariesCard } from "./components/DictionariesCard";
import { ProductsListCard } from "./components/ProductsListCard";
import type { ProductSortKey } from "./components/ProductsListCard";
import { compareTableValues } from "../../utils/tableSort";
import type { SortDirection } from "../../utils/tableSort";
import { ProductCreateCard } from "./components/ProductCreateCard";

const SEARCH_LIMIT = 20;
const DICTIONARY_LIMIT = 500;
const PRODUCT_PAGE_SIZE_OPTIONS = [10, 20, 30];
const TITLE_MIN_LEN = 4;
const TITLE_MAX_LEN = 32;
const IMAGE_URL_MAX_LEN = 128;
const DICT_TITLE_MAX_LEN = 32;
const METRICS_MAX = 1_000_000;

function getProductImage(url?: string | null): string {
  return url?.trim() ? url : "https://placehold.co/96x96?text=Нет+Фото";
}

function normalizeTitle(value: string): string {
  return value.trim().toLowerCase();
}

function hasExactTitleMatch<T extends { title: string }>(items: T[], title: string): boolean {
  const normalized = normalizeTitle(title);
  if (!normalized) return false;
  return items.some((item) => normalizeTitle(item.title) === normalized);
}

function findExactTitleMatch<T extends { title: string }>(items: T[], title: string): T | null {
  const normalized = normalizeTitle(title);
  if (!normalized) return null;
  return items.find((item) => normalizeTitle(item.title) === normalized) ?? null;
}

interface ProductsViewProps {
  onProductsChanged?: () => Promise<void> | void;
  canEdit?: boolean;
}

export function ProductsView({ onProductsChanged, canEdit = true }: ProductsViewProps) {
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [producers, setProducers] = useState<ProducerDto[]>([]);
  const [grades, setGrades] = useState<GradeDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [filterTitleQuery, setFilterTitleQuery] = useState("");
  const [filterCategory, setFilterCategory] = useState<CategoryDto | null>(null);
  const [filterProducer, setFilterProducer] = useState<ProducerDto | null>(null);
  const [filterCategoryQuery, setFilterCategoryQuery] = useState("");
  const [filterProducerQuery, setFilterProducerQuery] = useState("");
  const [filterCategoryOptions, setFilterCategoryOptions] = useState<CategoryDto[]>([]);
  const [filterProducerOptions, setFilterProducerOptions] = useState<ProducerDto[]>([]);
  const [filterCategoryLoading, setFilterCategoryLoading] = useState(false);
  const [filterProducerLoading, setFilterProducerLoading] = useState(false);
  const [productsPageSize, setProductsPageSize] = useState(10);
  const [productsPage, setProductsPage] = useState(0);
  const [productSortKey, setProductSortKey] = useState<ProductSortKey>("title");
  const [productSortDirection, setProductSortDirection] = useState<SortDirection>("asc");

  const [newCategoryTitle, setNewCategoryTitle] = useState("");
  const [newProducerTitle, setNewProducerTitle] = useState("");
  const [newGradeTitle, setNewGradeTitle] = useState("");
  const [categoryTitleSuggestions, setCategoryTitleSuggestions] = useState<CategoryDto[]>([]);
  const [producerTitleSuggestions, setProducerTitleSuggestions] = useState<ProducerDto[]>([]);
  const [gradeTitleSuggestions, setGradeTitleSuggestions] = useState<GradeDto[]>([]);

  const normalizedNewCategoryTitle = newCategoryTitle.trim();
  const normalizedNewProducerTitle = newProducerTitle.trim();
  const normalizedNewGradeTitle = newGradeTitle.trim();
  const categoryTitleInvalid =
    normalizedNewCategoryTitle.length > 0 &&
    (normalizedNewCategoryTitle.length < TITLE_MIN_LEN || normalizedNewCategoryTitle.length > TITLE_MAX_LEN);
  const producerTitleInvalid =
    normalizedNewProducerTitle.length > 0 &&
    (normalizedNewProducerTitle.length < TITLE_MIN_LEN || normalizedNewProducerTitle.length > TITLE_MAX_LEN);
  const gradeTitleInvalid =
    normalizedNewGradeTitle.length > 0 &&
    (normalizedNewGradeTitle.length < TITLE_MIN_LEN || normalizedNewGradeTitle.length > TITLE_MAX_LEN);

  const [form, setForm] = useState({
    title: "",
    imageUrl: "",
    category: null as CategoryDto | null,
    producer: null as ProducerDto | null,
    grade: null as GradeDto | null,
    weightG: "",
    volumeMl: "",
    shelfLifeDays: "",
  });
  const [categoryQuery, setCategoryQuery] = useState("");
  const [producerQuery, setProducerQuery] = useState("");
  const [gradeQuery, setGradeQuery] = useState("");
  const [categoryOptions, setCategoryOptions] = useState<CategoryDto[]>([]);
  const [producerOptions, setProducerOptions] = useState<ProducerDto[]>([]);
  const [gradeOptions, setGradeOptions] = useState<GradeDto[]>([]);
  const [categoryOptionsLoading, setCategoryOptionsLoading] = useState(false);
  const [producerOptionsLoading, setProducerOptionsLoading] = useState(false);
  const [gradeOptionsLoading, setGradeOptionsLoading] = useState(false);

  const loadDictionaries = async () => {
    const [categoryItems, producerItems, gradeItems] = await Promise.all([
      groceryApi.getCategories({ limit: DICTIONARY_LIMIT }),
      groceryApi.getProducers({ limit: DICTIONARY_LIMIT }),
      groceryApi.getGrades({ limit: DICTIONARY_LIMIT }),
    ]);
    setCategories(categoryItems);
    setProducers(producerItems);
    setGrades(gradeItems);
  };

  const loadProducts = async () => {
    setLoading(true);
    setError(null);
    try {
      const list = await groceryApi.getProducts({
        categoryId: filterCategory?.id,
        producerId: filterProducer?.id,
        query: filterTitleQuery.trim() || undefined,
        limit: DICTIONARY_LIMIT,
      });
      setProducts(list);
      setProductsPage(0);
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось загрузить товары.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void loadDictionaries();
    void loadProducts();
  }, []);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      setFilterCategoryLoading(true);
      try {
        const items = await groceryApi.getCategories({ query: filterCategoryQuery, limit: SEARCH_LIMIT });
        if (active) setFilterCategoryOptions(items);
      } finally {
        if (active) setFilterCategoryLoading(false);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [filterCategoryQuery]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      setFilterProducerLoading(true);
      try {
        const items = await groceryApi.getProducers({ query: filterProducerQuery, limit: SEARCH_LIMIT });
        if (active) setFilterProducerOptions(items);
      } finally {
        if (active) setFilterProducerLoading(false);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [filterProducerQuery]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      setCategoryOptionsLoading(true);
      try {
        const items = await groceryApi.getCategories({ query: categoryQuery, limit: SEARCH_LIMIT });
        if (active) setCategoryOptions(items);
      } finally {
        if (active) setCategoryOptionsLoading(false);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [categoryQuery]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      setProducerOptionsLoading(true);
      try {
        const items = await groceryApi.getProducers({ query: producerQuery, limit: SEARCH_LIMIT });
        if (active) setProducerOptions(items);
      } finally {
        if (active) setProducerOptionsLoading(false);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [producerQuery]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      setGradeOptionsLoading(true);
      try {
        const items = await groceryApi.getGrades({ query: gradeQuery, limit: SEARCH_LIMIT });
        if (active) setGradeOptions(items);
      } finally {
        if (active) setGradeOptionsLoading(false);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [gradeQuery]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      if (!newCategoryTitle.trim()) {
        setCategoryTitleSuggestions([]);
        return;
      }
      try {
        const items = await groceryApi.getCategories({ query: newCategoryTitle, limit: SEARCH_LIMIT });
        if (active) setCategoryTitleSuggestions(items);
      } catch {
        if (active) setCategoryTitleSuggestions([]);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [newCategoryTitle]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      if (!newProducerTitle.trim()) {
        setProducerTitleSuggestions([]);
        return;
      }
      try {
        const items = await groceryApi.getProducers({ query: newProducerTitle, limit: SEARCH_LIMIT });
        if (active) setProducerTitleSuggestions(items);
      } catch {
        if (active) setProducerTitleSuggestions([]);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [newProducerTitle]);

  useEffect(() => {
    let active = true;
    const timeoutId = window.setTimeout(async () => {
      if (!newGradeTitle.trim()) {
        setGradeTitleSuggestions([]);
        return;
      }
      try {
        const items = await groceryApi.getGrades({ query: newGradeTitle, limit: SEARCH_LIMIT });
        if (active) setGradeTitleSuggestions(items);
      } catch {
        if (active) setGradeTitleSuggestions([]);
      }
    }, 250);

    return () => {
      active = false;
      window.clearTimeout(timeoutId);
    };
  }, [newGradeTitle]);

  const categoryDuplicate = useMemo(
    () => hasExactTitleMatch(categoryTitleSuggestions, newCategoryTitle),
    [categoryTitleSuggestions, newCategoryTitle],
  );
  const producerDuplicate = useMemo(
    () => hasExactTitleMatch(producerTitleSuggestions, newProducerTitle),
    [producerTitleSuggestions, newProducerTitle],
  );
  const gradeDuplicate = useMemo(
    () => hasExactTitleMatch(gradeTitleSuggestions, newGradeTitle),
    [gradeTitleSuggestions, newGradeTitle],
  );
  const productsPageCount = Math.max(1, Math.ceil(products.length / productsPageSize));
  const visibleProducts = useMemo(() =>
    [...products]
      .sort((left, right) => compareTableValues(left[productSortKey], right[productSortKey], productSortDirection))
      .slice(productsPage * productsPageSize, productsPage * productsPageSize + productsPageSize),
    [products, productsPage, productsPageSize, productSortKey, productSortDirection],
  );
  const categoryWillBeCreated = useMemo(
    () => !!categoryQuery.trim() && !form.category && !hasExactTitleMatch(categories, categoryQuery),
    [categories, categoryQuery, form.category],
  );
  const producerWillBeCreated = useMemo(
    () => !!producerQuery.trim() && !form.producer && !hasExactTitleMatch(producers, producerQuery),
    [producerQuery, form.producer, producers],
  );
  const gradeWillBeCreated = useMemo(
    () => !!gradeQuery.trim() && !form.grade && !hasExactTitleMatch(grades, gradeQuery),
    [gradeQuery, form.grade, grades],
  );

  const normalizedProductTitle = form.title.trim();
  const normalizedProductImageUrl = form.imageUrl.trim();
  const normalizedCategoryInput = categoryQuery.trim();
  const normalizedProducerInput = producerQuery.trim();
  const normalizedGradeInput = gradeQuery.trim();

  const productTitleInvalid =
    normalizedProductTitle.length > 0 && (normalizedProductTitle.length < TITLE_MIN_LEN || normalizedProductTitle.length > TITLE_MAX_LEN);
  const productImageUrlInvalid =
    normalizedProductImageUrl.length > 0 &&
    (normalizedProductImageUrl.length < TITLE_MIN_LEN || normalizedProductImageUrl.length > IMAGE_URL_MAX_LEN);

  const categoryInputInvalid =
    !form.category &&
    normalizedCategoryInput.length > 0 &&
    (normalizedCategoryInput.length < TITLE_MIN_LEN || normalizedCategoryInput.length > DICT_TITLE_MAX_LEN);
  const producerInputInvalid =
    !form.producer &&
    normalizedProducerInput.length > 0 &&
    (normalizedProducerInput.length < TITLE_MIN_LEN || normalizedProducerInput.length > DICT_TITLE_MAX_LEN);
  const gradeInputInvalid =
    !form.grade &&
    normalizedGradeInput.length > 0 &&
    (normalizedGradeInput.length < TITLE_MIN_LEN || normalizedGradeInput.length > DICT_TITLE_MAX_LEN);

  const parseOptionalInt = (value: string): number | null => {
    const trimmed = value.trim();
    if (!trimmed) return null;
    const n = Number(trimmed);
    if (!Number.isFinite(n) || !Number.isInteger(n)) return NaN;
    return n;
  };

  const weightParsed = parseOptionalInt(form.weightG);
  const volumeParsed = parseOptionalInt(form.volumeMl);
  const shelfLifeParsed = parseOptionalInt(form.shelfLifeDays);
  const weightInvalid =
    form.weightG.trim().length > 0 && (Number.isNaN(weightParsed) || weightParsed! < 0 || weightParsed! > METRICS_MAX);
  const volumeInvalid =
    form.volumeMl.trim().length > 0 && (Number.isNaN(volumeParsed) || volumeParsed! < 0 || volumeParsed! > METRICS_MAX);
  const shelfLifeInvalid =
    form.shelfLifeDays.trim().length > 0 &&
    (Number.isNaN(shelfLifeParsed) || shelfLifeParsed! < 1 || shelfLifeParsed! > METRICS_MAX);

  const categoryMissing = !form.category && normalizedCategoryInput.length === 0;
  const producerMissing = !form.producer && normalizedProducerInput.length === 0;

  const canCreateProduct =
    normalizedProductTitle.length >= TITLE_MIN_LEN &&
    !productTitleInvalid &&
    !productImageUrlInvalid &&
    !categoryMissing &&
    !producerMissing &&
    !categoryInputInvalid &&
    !producerInputInvalid &&
    !gradeInputInvalid &&
    !weightInvalid &&
    !volumeInvalid &&
    !shelfLifeInvalid;

  const checkDuplicateBeforeCreate = async (
    findItems: (value: string) => Promise<Array<{ title: string }>>,
    title: string,
    entityTitle: string,
  ): Promise<boolean> => {
    const matches = await findItems(title);
    if (hasExactTitleMatch(matches, title)) {
      setError(`${entityTitle} с таким названием уже существует.`);
      return true;
    }
    return false;
  };

  const handleCreateTitleEntity = async (
    create: (body: { title: string }) => Promise<unknown>,
    findItems: (value: string) => Promise<Array<{ title: string }>>,
    title: string,
    entityTitle: string,
    reset: () => void,
  ) => {
    const trimmed = title.trim();
    if (!trimmed) return;
    if (trimmed.length < TITLE_MIN_LEN) {
      setError(`${entityTitle}: минимум ${TITLE_MIN_LEN} символа.`);
      return;
    }
    if (trimmed.length > DICT_TITLE_MAX_LEN) {
      setError(`${entityTitle}: название должно быть не длиннее ${DICT_TITLE_MAX_LEN} символов.`);
      return;
    }
    setError(null);
    try {
      const hasDuplicate = await checkDuplicateBeforeCreate(findItems, trimmed, entityTitle);
      if (hasDuplicate) return;
      await create({ title: trimmed });
      await loadDictionaries();
      reset();
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось создать запись.");
    }
  };

  const handleCreateProduct = async () => {
    if (!normalizedProductTitle || categoryMissing || producerMissing) {
      setError("Для товара обязательны название, категория и производитель (выберите или введите).");
      return;
    }
    if (productTitleInvalid) {
      setError(`Название товара: от ${TITLE_MIN_LEN} до ${TITLE_MAX_LEN} символов.`);
      return;
    }
    if (productImageUrlInvalid) {
      setError(`URL изображения: от ${TITLE_MIN_LEN} до ${IMAGE_URL_MAX_LEN} символов (или пусто).`);
      return;
    }
    if (categoryInputInvalid) {
      setError(`Категория: от ${TITLE_MIN_LEN} до ${DICT_TITLE_MAX_LEN} символов.`);
      return;
    }
    if (producerInputInvalid) {
      setError(`Производитель: от ${TITLE_MIN_LEN} до ${DICT_TITLE_MAX_LEN} символов.`);
      return;
    }
    if (gradeInputInvalid) {
      setError(`Сорт: от ${TITLE_MIN_LEN} до ${DICT_TITLE_MAX_LEN} символов.`);
      return;
    }
    if (weightInvalid) {
      setError(`Вес: целое число от 0 до ${METRICS_MAX}.`);
      return;
    }
    if (volumeInvalid) {
      setError(`Объем: целое число от 0 до ${METRICS_MAX}.`);
      return;
    }
    if (shelfLifeInvalid) {
      setError(`Срок годности: целое число от 1 до ${METRICS_MAX}.`);
      return;
    }
    setError(null);
    try {
      const categoryInput = normalizedCategoryInput;
      const producerInput = normalizedProducerInput;
      const gradeInput = normalizedGradeInput;

      let categoryId = form.category?.id ?? findExactTitleMatch(categories, categoryInput)?.id;
      if (!categoryId) {
        const createdCategory = await groceryApi.createCategory({ title: categoryInput });
        categoryId = createdCategory.id;
      }

      let producerId = form.producer?.id ?? findExactTitleMatch(producers, producerInput)?.id;
      if (!producerId) {
        const createdProducer = await groceryApi.createProducer({ title: producerInput });
        producerId = createdProducer.id;
      }

      let gradeId: number | null = form.grade?.id ?? null;
      if (!gradeId && gradeInput) {
        gradeId = findExactTitleMatch(grades, gradeInput)?.id ?? null;
      }
      if (!gradeId && gradeInput) {
        const createdGrade = await groceryApi.createGrade({ title: gradeInput });
        gradeId = createdGrade.id;
      }

      await groceryApi.createProduct({
        title: normalizedProductTitle,
        imageUrl: normalizedProductImageUrl || undefined,
        categoryId,
        producerId,
        gradeId,
        weightG: weightParsed,
        volumeMl: volumeParsed,
        shelfLifeDays: shelfLifeParsed,
      });
      setForm({
        title: "",
        imageUrl: "",
        category: null,
        producer: null,
        grade: null,
        weightG: "",
        volumeMl: "",
        shelfLifeDays: "",
      });
      setCategoryQuery("");
      setProducerQuery("");
      setGradeQuery("");
      await loadDictionaries();
      await loadProducts();
      await onProductsChanged?.();
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось создать товар.");
    }
  };

  return (
    <Stack spacing={2}>
      <Typography variant="h5">Товары</Typography>
      {error && <Alert severity="error">{error}</Alert>}

      {canEdit && <Grid container spacing={2}>
        <Grid size={{ xs: 12 }}>
          <DictionariesCard
            newCategoryTitle={newCategoryTitle}
            newProducerTitle={newProducerTitle}
            newGradeTitle={newGradeTitle}
            categoryDuplicate={categoryDuplicate}
            producerDuplicate={producerDuplicate}
            gradeDuplicate={gradeDuplicate}
            categoryTitleInvalid={categoryTitleInvalid}
            producerTitleInvalid={producerTitleInvalid}
            gradeTitleInvalid={gradeTitleInvalid}
            categorySuggestions={categoryTitleSuggestions.map((item) => item.title)}
            producerSuggestions={producerTitleSuggestions.map((item) => item.title)}
            gradeSuggestions={gradeTitleSuggestions.map((item) => item.title)}
            onCategoryTitleChange={setNewCategoryTitle}
            onProducerTitleChange={setNewProducerTitle}
            onGradeTitleChange={setNewGradeTitle}
            onCreateCategory={() =>
              void handleCreateTitleEntity(
                groceryApi.createCategory,
                (value) => groceryApi.getCategories({ query: value, limit: SEARCH_LIMIT }),
                newCategoryTitle,
                "Категория",
                () => setNewCategoryTitle(""),
              )
            }
            onCreateProducer={() =>
              void handleCreateTitleEntity(
                groceryApi.createProducer,
                (value) => groceryApi.getProducers({ query: value, limit: SEARCH_LIMIT }),
                newProducerTitle,
                "Производитель",
                () => setNewProducerTitle(""),
              )
            }
            onCreateGrade={() =>
              void handleCreateTitleEntity(
                groceryApi.createGrade,
                (value) => groceryApi.getGrades({ query: value, limit: SEARCH_LIMIT }),
                newGradeTitle,
                "Сорт",
                () => setNewGradeTitle(""),
              )
            }
          />
        </Grid>

        <Grid size={{ xs: 12 }}>
          <ProductCreateCard
            form={form}
            categoryQuery={categoryQuery}
            producerQuery={producerQuery}
            gradeQuery={gradeQuery}
            categoryOptions={categoryOptions}
            producerOptions={producerOptions}
            gradeOptions={gradeOptions}
            categoryOptionsLoading={categoryOptionsLoading}
            producerOptionsLoading={producerOptionsLoading}
            gradeOptionsLoading={gradeOptionsLoading}
            categoryWillBeCreated={categoryWillBeCreated}
            producerWillBeCreated={producerWillBeCreated}
            gradeWillBeCreated={gradeWillBeCreated}
            titleError={productTitleInvalid}
            imageUrlError={productImageUrlInvalid}
            categoryError={categoryMissing || categoryInputInvalid}
            producerError={producerMissing || producerInputInvalid}
            gradeError={gradeInputInvalid}
            weightError={weightInvalid}
            volumeError={volumeInvalid}
            shelfLifeError={shelfLifeInvalid}
            canCreate={canCreateProduct}
            onFormChange={setForm}
            onCategoryQueryChange={(value, reason) => {
              if (reason === "reset" && !value) return;
              setCategoryQuery(value);
              if (form.category && normalizeTitle(form.category.title) !== normalizeTitle(value)) {
                setForm((prev) => ({ ...prev, category: null }));
              }
            }}
            onProducerQueryChange={(value, reason) => {
              if (reason === "reset" && !value) return;
              setProducerQuery(value);
              if (form.producer && normalizeTitle(form.producer.title) !== normalizeTitle(value)) {
                setForm((prev) => ({ ...prev, producer: null }));
              }
            }}
            onGradeQueryChange={(value, reason) => {
              if (reason === "reset" && !value) return;
              setGradeQuery(value);
              if (form.grade && normalizeTitle(form.grade.title) !== normalizeTitle(value)) {
                setForm((prev) => ({ ...prev, grade: null }));
              }
            }}
            onCreateProduct={handleCreateProduct}
          />
        </Grid>
      </Grid>}

      <ProductsListCard
        sortKey={productSortKey}
        sortDirection={productSortDirection}
        onSortChange={(key) => {
          setProductSortDirection((current) => productSortKey === key && current === "asc" ? "desc" : "asc");
          setProductSortKey(key);
          setProductsPage(0);
        }}
        loading={loading}
        products={products}
        visibleProducts={visibleProducts}
        productsPage={productsPage}
        productsPageSize={productsPageSize}
        productsPageCount={productsPageCount}
        pageSizeOptions={PRODUCT_PAGE_SIZE_OPTIONS}
        filterTitleQuery={filterTitleQuery}
        filterCategory={filterCategory}
        filterProducer={filterProducer}
        filterCategoryQuery={filterCategoryQuery}
        filterProducerQuery={filterProducerQuery}
        filterCategoryOptions={filterCategoryOptions}
        filterProducerOptions={filterProducerOptions}
        filterCategoryLoading={filterCategoryLoading}
        filterProducerLoading={filterProducerLoading}
        onFilterTitleQueryChange={setFilterTitleQuery}
        onFilterCategoryQueryChange={(value, reason) => {
          if (reason === "reset" && !value) return;
          setFilterCategoryQuery(value);
        }}
        onFilterProducerQueryChange={(value, reason) => {
          if (reason === "reset" && !value) return;
          setFilterProducerQuery(value);
        }}
        onFilterCategoryChange={(value) => {
          setFilterCategory(value);
          setFilterCategoryQuery(value?.title ?? "");
        }}
        onFilterProducerChange={(value) => {
          setFilterProducer(value);
          setFilterProducerQuery(value?.title ?? "");
        }}
        onApplyFilters={loadProducts}
        onPageChange={setProductsPage}
        onPageSizeChange={(nextPageSize) => {
          setProductsPageSize(nextPageSize);
          setProductsPage(0);
        }}
        getProductImage={getProductImage}
      />
    </Stack>
  );
}
