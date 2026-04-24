import { useEffect, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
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
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { CategoryDto, GradeDto, ProducerDto, ProductDto } from "../../types";

const EMPTY = "";

function getProductImage(url?: string | null): string {
  return url?.trim() ? url : "https://placehold.co/96x96?text=Нет+Фото";
}

export function ProductsView() {
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [producers, setProducers] = useState<ProducerDto[]>([]);
  const [grades, setGrades] = useState<GradeDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [filterCategoryId, setFilterCategoryId] = useState<string>(EMPTY);
  const [filterProducerId, setFilterProducerId] = useState<string>(EMPTY);

  const [newCategoryTitle, setNewCategoryTitle] = useState("");
  const [newProducerTitle, setNewProducerTitle] = useState("");
  const [newGradeTitle, setNewGradeTitle] = useState("");

  const [form, setForm] = useState({
    title: "",
    imageUrl: "",
    categoryId: "",
    producerId: "",
    gradeId: "",
    weightG: "",
    volumeMl: "",
  });

  const loadDictionaries = async () => {
    const [categoryItems, producerItems, gradeItems] = await Promise.all([
      groceryApi.getCategories(),
      groceryApi.getProducers(),
      groceryApi.getGrades(),
    ]);
    setCategories(categoryItems);
    setProducers(producerItems);
    setGrades(gradeItems);
  };

  const loadProducts = async () => {
    setLoading(true);
    setError(null);
    try {
      const list = await groceryApi.getProducts(
        filterCategoryId ? Number(filterCategoryId) : undefined,
        filterProducerId ? Number(filterProducerId) : undefined,
      );
      setProducts(list);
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

  const handleCreateTitleEntity = async (
    create: (body: { title: string }) => Promise<unknown>,
    title: string,
    reset: () => void,
  ) => {
    if (!title.trim()) return;
    setError(null);
    try {
      await create({ title: title.trim() });
      await loadDictionaries();
      reset();
    } catch (e) {
      setError(e instanceof ApiError ? e.message : "Не удалось создать запись.");
    }
  };

  const handleCreateProduct = async () => {
    if (!form.title.trim() || !form.categoryId || !form.producerId) {
      setError("Для товара обязательны название, категория и производитель.");
      return;
    }
    setError(null);
    try {
      await groceryApi.createProduct({
        title: form.title.trim(),
        imageUrl: form.imageUrl.trim() || undefined,
        categoryId: Number(form.categoryId),
        producerId: Number(form.producerId),
        gradeId: form.gradeId ? Number(form.gradeId) : null,
        weightG: form.weightG ? Number(form.weightG) : null,
        volumeMl: form.volumeMl ? Number(form.volumeMl) : null,
      });
      setForm({
        title: "",
        imageUrl: "",
        categoryId: "",
        producerId: "",
        gradeId: "",
        weightG: "",
        volumeMl: "",
      });
      await loadProducts();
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
                <TextField
                  size="small"
                  label="Новая категория"
                  value={newCategoryTitle}
                  onChange={(event) => setNewCategoryTitle(event.target.value)}
                />
                <Button
                  variant="outlined"
                  onClick={() =>
                    handleCreateTitleEntity(groceryApi.createCategory, newCategoryTitle, () =>
                      setNewCategoryTitle(""),
                    )
                  }
                >
                  Добавить категорию
                </Button>

                <TextField
                  size="small"
                  label="Новый производитель"
                  value={newProducerTitle}
                  onChange={(event) => setNewProducerTitle(event.target.value)}
                />
                <Button
                  variant="outlined"
                  onClick={() =>
                    handleCreateTitleEntity(groceryApi.createProducer, newProducerTitle, () =>
                      setNewProducerTitle(""),
                    )
                  }
                >
                  Добавить производителя
                </Button>

                <TextField
                  size="small"
                  label="Новый сорт"
                  value={newGradeTitle}
                  onChange={(event) => setNewGradeTitle(event.target.value)}
                />
                <Button
                  variant="outlined"
                  onClick={() =>
                    handleCreateTitleEntity(groceryApi.createGrade, newGradeTitle, () => setNewGradeTitle(""))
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
                    <TextField
                      size="small"
                      select
                      fullWidth
                      label="Категория"
                      value={form.categoryId}
                      onChange={(event) => setForm((prev) => ({ ...prev, categoryId: event.target.value }))}
                    >
                      {categories.map((category) => (
                        <MenuItem key={category.id} value={String(category.id)}>
                          {category.title}
                        </MenuItem>
                      ))}
                    </TextField>
                  </Grid>
                  <Grid size={{ xs: 12, md: 4 }}>
                    <TextField
                      size="small"
                      select
                      fullWidth
                      label="Производитель"
                      value={form.producerId}
                      onChange={(event) => setForm((prev) => ({ ...prev, producerId: event.target.value }))}
                    >
                      {producers.map((producer) => (
                        <MenuItem key={producer.id} value={String(producer.id)}>
                          {producer.title}
                        </MenuItem>
                      ))}
                    </TextField>
                  </Grid>
                  <Grid size={{ xs: 12, md: 4 }}>
                    <TextField
                      size="small"
                      select
                      fullWidth
                      label="Сорт (необязательно)"
                      value={form.gradeId}
                      onChange={(event) => setForm((prev) => ({ ...prev, gradeId: event.target.value }))}
                    >
                      <MenuItem value={EMPTY}>Без сорта</MenuItem>
                      {grades.map((grade) => (
                        <MenuItem key={grade.id} value={String(grade.id)}>
                          {grade.title}
                        </MenuItem>
                      ))}
                    </TextField>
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
              <Grid size={{ xs: 12, md: 4 }}>
                <TextField
                  size="small"
                  select
                  fullWidth
                  label="Фильтр по категории"
                  value={filterCategoryId}
                  onChange={(event) => setFilterCategoryId(event.target.value)}
                >
                  <MenuItem value={EMPTY}>Все категории</MenuItem>
                  {categories.map((category) => (
                    <MenuItem key={category.id} value={String(category.id)}>
                      {category.title}
                    </MenuItem>
                  ))}
                </TextField>
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <TextField
                  size="small"
                  select
                  fullWidth
                  label="Фильтр по производителю"
                  value={filterProducerId}
                  onChange={(event) => setFilterProducerId(event.target.value)}
                >
                  <MenuItem value={EMPTY}>Все производители</MenuItem>
                  {producers.map((producer) => (
                    <MenuItem key={producer.id} value={String(producer.id)}>
                      {producer.title}
                    </MenuItem>
                  ))}
                </TextField>
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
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
                  </TableRow>
                </TableHead>
                <TableBody>
                  {products.map((product) => (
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
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </Stack>
        </CardContent>
      </Card>
    </Stack>
  );
}
