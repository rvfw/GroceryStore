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

const SEARCH_LIMIT = 20;
const DICTIONARY_LIMIT = 500;
const PRODUCT_PAGE_SIZE_OPTIONS = [10, 20, 30];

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
}

export function ProductsView({ onProductsChanged }: ProductsViewProps) {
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

  const [newCategoryTitle, setNewCategoryTitle] = useState("");
  const [newProducerTitle, setNewProducerTitle] = useState("");
  const [newGradeTitle, setNewGradeTitle] = useState("");
  const [categoryTitleSuggestions, setCategoryTitleSuggestions] = useState<CategoryDto[]>([]);
  const [producerTitleSuggestions, setProducerTitleSuggestions] = useState<ProducerDto[]>([]);
  const [gradeTitleSuggestions, setGradeTitleSuggestions] = useState<GradeDto[]>([]);

  const [form, setForm] = useState({
    title: "",
    imageUrl: "",
    category: null as CategoryDto | null,
    producer: null as ProducerDto | null,
    grade: null as GradeDto | null,
    weightG: "",
    volumeMl: "",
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
  const visibleProducts = useMemo(
    () => products.slice(productsPage * productsPageSize, productsPage * productsPageSize + productsPageSize),
    [products, productsPage, productsPageSize],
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
    if (!form.title.trim() || (!form.category && !categoryQuery.trim()) || (!form.producer && !producerQuery.trim())) {
      setError("Для товара обязательны название, категория и производитель (выберите или введите).");
      return;
    }
    setError(null);
    try {
      const categoryInput = categoryQuery.trim();
      const producerInput = producerQuery.trim();
      const gradeInput = gradeQuery.trim();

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
        title: form.title.trim(),
        imageUrl: form.imageUrl.trim() || undefined,
        categoryId,
        producerId,
        gradeId,
        weightG: form.weightG ? Number(form.weightG) : null,
        volumeMl: form.volumeMl ? Number(form.volumeMl) : null,
      });
      setForm({
        title: "",
        imageUrl: "",
        category: null,
        producer: null,
        grade: null,
        weightG: "",
        volumeMl: "",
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

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Справочники</Typography>
                <Autocomplete
                  freeSolo
                  options={categoryTitleSuggestions.map((item) => item.title)}
                  inputValue={newCategoryTitle}
                  onInputChange={(_, value) => setNewCategoryTitle(value)}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Новая категория"
                      helperText={categoryDuplicate ? "Категория с таким названием уже существует." : " "}
                      error={categoryDuplicate}
                    />
                  )}
                />
                <Button
                  variant="outlined"
                  disabled={!newCategoryTitle.trim() || categoryDuplicate}
                  onClick={() =>
                    handleCreateTitleEntity(
                      groceryApi.createCategory,
                      (value) => groceryApi.getCategories({ query: value, limit: SEARCH_LIMIT }),
                      newCategoryTitle,
                      "Категория",
                      () => setNewCategoryTitle(""),
                    )
                  }
                >
                  Добавить категорию
                </Button>

                <Autocomplete
                  freeSolo
                  options={producerTitleSuggestions.map((item) => item.title)}
                  inputValue={newProducerTitle}
                  onInputChange={(_, value) => setNewProducerTitle(value)}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Новый производитель"
                      helperText={producerDuplicate ? "Производитель с таким названием уже существует." : " "}
                      error={producerDuplicate}
                    />
                  )}
                />
                <Button
                  variant="outlined"
                  disabled={!newProducerTitle.trim() || producerDuplicate}
                  onClick={() =>
                    handleCreateTitleEntity(
                      groceryApi.createProducer,
                      (value) => groceryApi.getProducers({ query: value, limit: SEARCH_LIMIT }),
                      newProducerTitle,
                      "Производитель",
                      () => setNewProducerTitle(""),
                    )
                  }
                >
                  Добавить производителя
                </Button>

                <Autocomplete
                  freeSolo
                  options={gradeTitleSuggestions.map((item) => item.title)}
                  inputValue={newGradeTitle}
                  onInputChange={(_, value) => setNewGradeTitle(value)}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label="Новый сорт"
                      helperText={gradeDuplicate ? "Сорт с таким названием уже существует." : " "}
                      error={gradeDuplicate}
                    />
                  )}
                />
                <Button
                  variant="outlined"
                  disabled={!newGradeTitle.trim() || gradeDuplicate}
                  onClick={() =>
                    handleCreateTitleEntity(
                      groceryApi.createGrade,
                      (value) => groceryApi.getGrades({ query: value, limit: SEARCH_LIMIT }),
                      newGradeTitle,
                      "Сорт",
                      () => setNewGradeTitle(""),
                    )
                  }
                >
                  Добавить сорт
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 8 }}>
          <Card>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">Создать товар</Typography>
                <TextField
                  size="small"
                  label="Название"
                  value={form.title}
                  onChange={(event) => setForm((prev) => ({ ...prev, title: event.target.value }))}
                />
                <TextField
                  size="small"
                  label="URL изображения (необязательно)"
                  value={form.imageUrl}
                  onChange={(event) => setForm((prev) => ({ ...prev, imageUrl: event.target.value }))}
                />
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 4 }}>
                    <Autocomplete
                      freeSolo
                      clearOnBlur={false}
                      options={categoryOptions}
                      loading={categoryOptionsLoading}
                      value={form.category}
                      inputValue={categoryQuery}
                      onInputChange={(_, value, reason) => {
                        if (reason === "reset" && !value) return;
                        setCategoryQuery(value);
                        if (form.category && normalizeTitle(form.category.title) !== normalizeTitle(value)) {
                          setForm((prev) => ({ ...prev, category: null }));
                        }
                      }}
                      onChange={(_, value) => setForm((prev) => ({ ...prev, category: value }))}
                      getOptionLabel={(option) => option.title}
                      isOptionEqualToValue={(option, value) => option.id === value.id}
                      renderInput={(params) => (
                        <TextField
                          {...params}
                          size="small"
                          label="Категория"
                          helperText={categoryWillBeCreated ? "Будет создана новая категория." : " "}
                        />
                      )}
                    />
                  </Grid>
                  <Grid size={{ xs: 12, md: 4 }}>
                    <Autocomplete
                      freeSolo
                      clearOnBlur={false}
                      options={producerOptions}
                      loading={producerOptionsLoading}
                      value={form.producer}
                      inputValue={producerQuery}
                      onInputChange={(_, value, reason) => {
                        if (reason === "reset" && !value) return;
                        setProducerQuery(value);
                        if (form.producer && normalizeTitle(form.producer.title) !== normalizeTitle(value)) {
                          setForm((prev) => ({ ...prev, producer: null }));
                        }
                      }}
                      onChange={(_, value) => setForm((prev) => ({ ...prev, producer: value }))}
                      getOptionLabel={(option) => option.title}
                      isOptionEqualToValue={(option, value) => option.id === value.id}
                      renderInput={(params) => (
                        <TextField
                          {...params}
                          size="small"
                          label="Производитель"
                          helperText={producerWillBeCreated ? "Будет создан новый производитель." : " "}
                        />
                      )}
                    />
                  </Grid>
                  <Grid size={{ xs: 12, md: 4 }}>
                    <Autocomplete
                      freeSolo
                      clearOnBlur={false}
                      options={gradeOptions}
                      loading={gradeOptionsLoading}
                      value={form.grade}
                      inputValue={gradeQuery}
                      onInputChange={(_, value, reason) => {
                        if (reason === "reset" && !value) return;
                        setGradeQuery(value);
                        if (form.grade && normalizeTitle(form.grade.title) !== normalizeTitle(value)) {
                          setForm((prev) => ({ ...prev, grade: null }));
                        }
                      }}
                      onChange={(_, value) => setForm((prev) => ({ ...prev, grade: value }))}
                      getOptionLabel={(option) => option.title}
                      isOptionEqualToValue={(option, value) => option.id === value.id}
                      renderInput={(params) => (
                        <TextField
                          {...params}
                          size="small"
                          label="Сорт (необязательно)"
                          helperText={gradeWillBeCreated ? "Будет создан новый сорт." : " "}
                        />
                      )}
                    />
                  </Grid>
                </Grid>
                <Grid container spacing={1}>
                  <Grid size={{ xs: 12, md: 6 }}>
                    <TextField
                      size="small"
                      fullWidth
                      type="number"
                      label="Вес, г (необязательно)"
                      value={form.weightG}
                      onChange={(event) => setForm((prev) => ({ ...prev, weightG: event.target.value }))}
                    />
                  </Grid>
                  <Grid size={{ xs: 12, md: 6 }}>
                    <TextField
                      size="small"
                      fullWidth
                      type="number"
                      label="Объем, мл (необязательно)"
                      value={form.volumeMl}
                      onChange={(event) => setForm((prev) => ({ ...prev, volumeMl: event.target.value }))}
                    />
                  </Grid>
                </Grid>
                <Button variant="contained" onClick={handleCreateProduct}>
                  Создать товар
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card>
        <CardContent>
          <Stack spacing={1.5}>
            <Typography variant="h6">Список товаров</Typography>
            <Grid container spacing={1}>
              <Grid size={{ xs: 12, md: 3 }}>
                <TextField
                  size="small"
                  fullWidth
                  label="Поиск по названию"
                  value={filterTitleQuery}
                  onChange={(event) => setFilterTitleQuery(event.target.value)}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 3 }}>
                <Autocomplete
                  forcePopupIcon={false}
                  options={filterCategoryOptions}
                  loading={filterCategoryLoading}
                  value={filterCategory}
                  inputValue={filterCategoryQuery}
                  onInputChange={(_, value, reason) => {
                    if (reason === "reset" && !value) return;
                    setFilterCategoryQuery(value);
                  }}
                  onChange={(_, value) => {
                    setFilterCategory(value);
                    setFilterCategoryQuery(value?.title ?? "");
                  }}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  renderInput={(params) => <TextField {...params} size="small" label="Фильтр по категории" />}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 3 }}>
                <Autocomplete
                  forcePopupIcon={false}
                  options={filterProducerOptions}
                  loading={filterProducerLoading}
                  value={filterProducer}
                  inputValue={filterProducerQuery}
                  onInputChange={(_, value, reason) => {
                    if (reason === "reset" && !value) return;
                    setFilterProducerQuery(value);
                  }}
                  onChange={(_, value) => {
                    setFilterProducer(value);
                    setFilterProducerQuery(value?.title ?? "");
                  }}
                  getOptionLabel={(option) => option.title}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  renderInput={(params) => <TextField {...params} size="small" label="Фильтр по производителю" />}
                />
              </Grid>
              <Grid size={{ xs: 12, md: 3 }}>
                <Button fullWidth variant="outlined" onClick={loadProducts}>
                  Применить фильтры
                </Button>
              </Grid>
            </Grid>

            {loading ? (
              <Box sx={{ display: "flex", justifyContent: "center", py: 2 }}>
                <CircularProgress size={24} />
              </Box>
            ) : (
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Изображение</TableCell>
                    <TableCell>Название</TableCell>
                    <TableCell>Категория</TableCell>
                    <TableCell>Производитель</TableCell>
                    <TableCell>Сорт</TableCell>
                    <TableCell>Вес, г</TableCell>
                    <TableCell>Объем, мл</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {visibleProducts.map((product) => (
                    <TableRow key={product.id}>
                      <TableCell>
                        <Box
                          component="img"
                          src={getProductImage(product.imageUrl)}
                          alt={product.title}
                          sx={{ width: 56, height: 56, borderRadius: 1, objectFit: "cover" }}
                        />
                      </TableCell>
                      <TableCell>{product.title}</TableCell>
                      <TableCell>{product.categoryTitle}</TableCell>
                      <TableCell>{product.producerTitle}</TableCell>
                      <TableCell>{product.gradeTitle ?? "-"}</TableCell>
                      <TableCell>{product.weightG ?? "-"}</TableCell>
                      <TableCell>{product.volumeMl ?? "-"}</TableCell>
                    </TableRow>
                  ))}
                  {!visibleProducts.length && (
                    <TableRow>
                      <TableCell colSpan={7} sx={{ textAlign: "center", py: 3 }}>
                        По выбранным фильтрам товары не найдены.
                      </TableCell>
                    </TableRow>
                  )}
                </TableBody>
              </Table>
            )}
            <TablePagination
              component="div"
              count={products.length}
              page={Math.min(productsPage, productsPageCount - 1)}
              onPageChange={(_, nextPage) => setProductsPage(nextPage)}
              rowsPerPage={productsPageSize}
              onRowsPerPageChange={(event) => {
                setProductsPageSize(Number(event.target.value));
                setProductsPage(0);
              }}
              rowsPerPageOptions={PRODUCT_PAGE_SIZE_OPTIONS}
              labelRowsPerPage="Строк на странице"
              labelDisplayedRows={({ from, to, count }) => `${from}-${to} из ${count !== -1 ? count : `более ${to}`}`}
            />
          </Stack>
        </CardContent>
      </Card>
    </Stack>
  );
}
