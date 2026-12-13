import { Autocomplete, Box, Button, Card, CardContent, CircularProgress, Grid, Stack, Table, TableBody, TableCell, TableHead, TablePagination, TableRow, TableSortLabel, TextField, Typography } from "@mui/material";
import type { SortDirection } from "../../../utils/tableSort";
import type { CategoryDto, ProducerDto, ProductDto } from "../../../types";

export type ProductSortKey = "title" | "categoryTitle" | "producerTitle" | "gradeTitle" | "weightG" | "volumeMl" | "shelfLifeDays";

interface ProductsListCardProps {
  sortKey: ProductSortKey;
  sortDirection: SortDirection;
  onSortChange: (key: ProductSortKey) => void;
  loading: boolean;
  products: ProductDto[];
  visibleProducts: ProductDto[];
  productsPage: number;
  productsPageSize: number;
  productsPageCount: number;
  pageSizeOptions: number[];
  filterTitleQuery: string;
  filterCategory: CategoryDto | null;
  filterProducer: ProducerDto | null;
  filterCategoryQuery: string;
  filterProducerQuery: string;
  filterCategoryOptions: CategoryDto[];
  filterProducerOptions: ProducerDto[];
  filterCategoryLoading: boolean;
  filterProducerLoading: boolean;
  onFilterTitleQueryChange: (value: string) => void;
  onFilterCategoryQueryChange: (value: string, reason: string) => void;
  onFilterProducerQueryChange: (value: string, reason: string) => void;
  onFilterCategoryChange: (value: CategoryDto | null) => void;
  onFilterProducerChange: (value: ProducerDto | null) => void;
  onApplyFilters: () => void;
  onPageChange: (nextPage: number) => void;
  onPageSizeChange: (nextPageSize: number) => void;
  getProductImage: (url?: string | null) => string;
}

export function ProductsListCard(props: ProductsListCardProps) {
  return (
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
                value={props.filterTitleQuery}
                onChange={(event) => props.onFilterTitleQueryChange(event.target.value)}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <Autocomplete
                forcePopupIcon={false}
                options={props.filterCategoryOptions}
                loading={props.filterCategoryLoading}
                value={props.filterCategory}
                inputValue={props.filterCategoryQuery}
                onInputChange={(_, value, reason) => props.onFilterCategoryQueryChange(value, reason)}
                onChange={(_, value) => props.onFilterCategoryChange(value)}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                renderInput={(params) => <TextField {...params} size="small" label="Фильтр по категории" />}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <Autocomplete
                forcePopupIcon={false}
                options={props.filterProducerOptions}
                loading={props.filterProducerLoading}
                value={props.filterProducer}
                inputValue={props.filterProducerQuery}
                onInputChange={(_, value, reason) => props.onFilterProducerQueryChange(value, reason)}
                onChange={(_, value) => props.onFilterProducerChange(value)}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                renderInput={(params) => <TextField {...params} size="small" label="Фильтр по производителю" />}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <Button fullWidth variant="outlined" onClick={props.onApplyFilters}>
                Применить фильтры
              </Button>
            </Grid>
          </Grid>

          {props.loading ? (
            <Box sx={{ display: "flex", justifyContent: "center", py: 2 }}>
              <CircularProgress size={24} />
            </Box>
          ) : (
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>Изображение</TableCell>
                  {([
                    ["title", "Название"],
                    ["categoryTitle", "Категория"],
                    ["producerTitle", "Производитель"],
                    ["gradeTitle", "Сорт"],
                    ["weightG", "Вес, г"],
                    ["volumeMl", "Объем, мл"],
                    ["shelfLifeDays", "Срок годности, дн."],
                  ] as const).map(([key, label]) => (
                    <TableCell key={key} sortDirection={props.sortKey === key ? props.sortDirection : false}>
                      <TableSortLabel
                        active={props.sortKey === key}
                        direction={props.sortKey === key ? props.sortDirection : "asc"}
                        onClick={() => props.onSortChange(key)}
                      >
                        {label}
                      </TableSortLabel>
                    </TableCell>
                  ))}
                </TableRow>
              </TableHead>
              <TableBody>
                {props.visibleProducts.map((product) => (
                  <TableRow key={product.id}>
                    <TableCell>
                      <Box
                        component="img"
                        src={props.getProductImage(product.imageUrl)}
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
                    <TableCell>{product.shelfLifeDays ?? "-"}</TableCell>
                  </TableRow>
                ))}
                {!props.visibleProducts.length && (
                  <TableRow>
                    <TableCell colSpan={8} sx={{ textAlign: "center", py: 3 }}>
                      По выбранным фильтрам товары не найдены.
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          )}
          <TablePagination
            component="div"
            count={props.products.length}
            page={Math.min(props.productsPage, props.productsPageCount - 1)}
            onPageChange={(_, nextPage) => props.onPageChange(nextPage)}
            rowsPerPage={props.productsPageSize}
            onRowsPerPageChange={(event) => props.onPageSizeChange(Number(event.target.value))}
            rowsPerPageOptions={props.pageSizeOptions}
            labelRowsPerPage="Строк на странице"
            labelDisplayedRows={({ from, to, count }) => `${from}-${to} из ${count !== -1 ? count : `более ${to}`}`}
          />
        </Stack>
      </CardContent>
    </Card>
  );
}
