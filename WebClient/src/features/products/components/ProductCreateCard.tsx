import { Autocomplete, Button, Card, CardContent, Grid, Stack, TextField, Typography } from "@mui/material";
import type { CategoryDto, GradeDto, ProducerDto } from "../../../types";

interface ProductFormState {
  title: string;
  imageUrl: string;
  category: CategoryDto | null;
  producer: ProducerDto | null;
  grade: GradeDto | null;
  weightG: string;
  volumeMl: string;
  shelfLifeDays: string;
}

interface ProductCreateCardProps {
  form: ProductFormState;
  categoryQuery: string;
  producerQuery: string;
  gradeQuery: string;
  categoryOptions: CategoryDto[];
  producerOptions: ProducerDto[];
  gradeOptions: GradeDto[];
  categoryOptionsLoading: boolean;
  producerOptionsLoading: boolean;
  gradeOptionsLoading: boolean;
  categoryWillBeCreated: boolean;
  producerWillBeCreated: boolean;
  gradeWillBeCreated: boolean;
  titleError: boolean;
  imageUrlError: boolean;
  categoryError: boolean;
  producerError: boolean;
  gradeError: boolean;
  weightError: boolean;
  volumeError: boolean;
  shelfLifeError: boolean;
  canCreate: boolean;
  onFormChange: (updater: (prev: ProductFormState) => ProductFormState) => void;
  onCategoryQueryChange: (value: string, reason: string) => void;
  onProducerQueryChange: (value: string, reason: string) => void;
  onGradeQueryChange: (value: string, reason: string) => void;
  onCreateProduct: () => void;
}

export function ProductCreateCard(props: ProductCreateCardProps) {
  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Создать товар</Typography>
          <TextField
            size="small"
            label="Название"
            value={props.form.title}
            error={props.titleError}
            helperText={props.titleError ? "От 4 до 32 символов." : " "}
            onChange={(event) => props.onFormChange((prev) => ({ ...prev, title: event.target.value }))}
          />
          <TextField
            size="small"
            label="URL изображения (необязательно)"
            value={props.form.imageUrl}
            error={props.imageUrlError}
            helperText={props.imageUrlError ? "От 4 до 128 символов (или пусто)." : " "}
            onChange={(event) => props.onFormChange((prev) => ({ ...prev, imageUrl: event.target.value }))}
          />
          <Grid container spacing={1}>
            <Grid size={{ xs: 12, md: 4 }}>
              <Autocomplete
                freeSolo
                clearOnBlur={false}
                options={props.categoryOptions}
                loading={props.categoryOptionsLoading}
                value={props.form.category}
                inputValue={props.categoryQuery}
                onInputChange={(_, value, reason) => props.onCategoryQueryChange(value, reason)}
                onChange={(_, value) => props.onFormChange((prev) => ({ ...prev, category: value }))}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Категория"
                    error={props.categoryError}
                    helperText={
                      props.categoryError
                        ? "Выберите или введите: от 4 до 32 символов."
                        : props.categoryWillBeCreated
                          ? "Будет создана новая категория."
                          : " "
                    }
                  />
                )}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 4 }}>
              <Autocomplete
                freeSolo
                clearOnBlur={false}
                options={props.producerOptions}
                loading={props.producerOptionsLoading}
                value={props.form.producer}
                inputValue={props.producerQuery}
                onInputChange={(_, value, reason) => props.onProducerQueryChange(value, reason)}
                onChange={(_, value) => props.onFormChange((prev) => ({ ...prev, producer: value }))}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Производитель"
                    error={props.producerError}
                    helperText={
                      props.producerError
                        ? "Выберите или введите: от 4 до 32 символов."
                        : props.producerWillBeCreated
                          ? "Будет создан новый производитель."
                          : " "
                    }
                  />
                )}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 4 }}>
              <Autocomplete
                freeSolo
                clearOnBlur={false}
                options={props.gradeOptions}
                loading={props.gradeOptionsLoading}
                value={props.form.grade}
                inputValue={props.gradeQuery}
                onInputChange={(_, value, reason) => props.onGradeQueryChange(value, reason)}
                onChange={(_, value) => props.onFormChange((prev) => ({ ...prev, grade: value }))}
                getOptionLabel={(option) => option.title}
                isOptionEqualToValue={(option, value) => option.id === value.id}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    size="small"
                    label="Сорт (необязательно)"
                    error={props.gradeError}
                    helperText={
                      props.gradeError
                        ? "От 4 до 32 символов (или пусто)."
                        : props.gradeWillBeCreated
                          ? "Будет создан новый сорт."
                          : " "
                    }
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
                value={props.form.weightG}
                error={props.weightError}
                helperText={props.weightError ? "Целое число от 0 до 1000000." : " "}
                onChange={(event) => props.onFormChange((prev) => ({ ...prev, weightG: event.target.value }))}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 6 }}>
              <TextField
                size="small"
                fullWidth
                type="number"
                label="Объем, мл (необязательно)"
                value={props.form.volumeMl}
                error={props.volumeError}
                helperText={props.volumeError ? "Целое число от 0 до 1000000." : " "}
                onChange={(event) => props.onFormChange((prev) => ({ ...prev, volumeMl: event.target.value }))}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 6 }}>
              <TextField
                size="small"
                fullWidth
                type="number"
                label="Срок годности, дней (необязательно)"
                value={props.form.shelfLifeDays}
                error={props.shelfLifeError}
                helperText={props.shelfLifeError ? "Целое число от 1 до 1000000." : " "}
                onChange={(event) => props.onFormChange((prev) => ({ ...prev, shelfLifeDays: event.target.value }))}
              />
            </Grid>
          </Grid>
          <Button variant="contained" onClick={props.onCreateProduct} disabled={!props.canCreate}>
            Создать товар
          </Button>
        </Stack>
      </CardContent>
    </Card>
  );
}
