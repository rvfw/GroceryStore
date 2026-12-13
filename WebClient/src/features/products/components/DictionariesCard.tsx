import { Autocomplete, Button, Card, CardContent, Grid, Stack, TextField, Typography } from "@mui/material";

interface DictionariesCardProps {
  newCategoryTitle: string;
  newProducerTitle: string;
  newGradeTitle: string;
  categoryDuplicate: boolean;
  producerDuplicate: boolean;
  gradeDuplicate: boolean;
  categoryTitleInvalid: boolean;
  producerTitleInvalid: boolean;
  gradeTitleInvalid: boolean;
  categorySuggestions: string[];
  producerSuggestions: string[];
  gradeSuggestions: string[];
  onCategoryTitleChange: (value: string) => void;
  onProducerTitleChange: (value: string) => void;
  onGradeTitleChange: (value: string) => void;
  onCreateCategory: () => void;
  onCreateProducer: () => void;
  onCreateGrade: () => void;
}

export function DictionariesCard(props: DictionariesCardProps) {
  const dictionaries = [
    {
      title: "Категория",
      heading: "Создание категории",
      inputLabel: "Новая категория",
      buttonLabel: "Добавить категорию",
      value: props.newCategoryTitle,
      duplicate: props.categoryDuplicate,
      invalid: props.categoryTitleInvalid,
      suggestions: props.categorySuggestions,
      onChange: props.onCategoryTitleChange,
      onCreate: props.onCreateCategory,
    },
    {
      title: "Производитель",
      heading: "Создание производителя",
      inputLabel: "Новый производитель",
      buttonLabel: "Добавить производителя",
      value: props.newProducerTitle,
      duplicate: props.producerDuplicate,
      invalid: props.producerTitleInvalid,
      suggestions: props.producerSuggestions,
      onChange: props.onProducerTitleChange,
      onCreate: props.onCreateProducer,
    },
    {
      title: "Сорт",
      heading: "Создание сорта",
      inputLabel: "Новый сорт",
      buttonLabel: "Добавить сорт",
      value: props.newGradeTitle,
      duplicate: props.gradeDuplicate,
      invalid: props.gradeTitleInvalid,
      suggestions: props.gradeSuggestions,
      onChange: props.onGradeTitleChange,
      onCreate: props.onCreateGrade,
    },
  ];

  return (
    <Grid container spacing={2}>
      {dictionaries.map((dictionary) => (
        <Grid key={dictionary.title} size={{ xs: 12, md: 4 }}>
          <Card sx={{ height: "100%" }}>
            <CardContent>
              <Stack spacing={1.5}>
                <Typography variant="h6">{dictionary.heading}</Typography>
                <Autocomplete
                  freeSolo
                  options={dictionary.suggestions}
                  inputValue={dictionary.value}
                  onInputChange={(_, value) => dictionary.onChange(value)}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      size="small"
                      label={dictionary.inputLabel}
                      helperText={dictionary.duplicate
                        ? `${dictionary.title} с таким названием уже существует.`
                        : dictionary.invalid ? "От 4 до 32 символов." : " "}
                      error={dictionary.duplicate || dictionary.invalid}
                    />
                  )}
                />
                <Button
                  variant="outlined"
                  disabled={!dictionary.value.trim() || dictionary.duplicate || dictionary.invalid}
                  onClick={dictionary.onCreate}
                >
                  {dictionary.buttonLabel}
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      ))}
    </Grid>
  );
}
