import { Autocomplete, Button, Card, CardContent, Stack, TextField, Typography } from "@mui/material";

interface DictionariesCardProps {
  newCategoryTitle: string;
  newProducerTitle: string;
  newGradeTitle: string;
  categoryDuplicate: boolean;
  producerDuplicate: boolean;
  gradeDuplicate: boolean;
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
  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Справочники</Typography>
          <Autocomplete
            freeSolo
            options={props.categorySuggestions}
            inputValue={props.newCategoryTitle}
            onInputChange={(_, value) => props.onCategoryTitleChange(value)}
            renderInput={(params) => (
              <TextField
                {...params}
                size="small"
                label="Новая категория"
                helperText={props.categoryDuplicate ? "Категория с таким названием уже существует." : " "}
                error={props.categoryDuplicate}
              />
            )}
          />
          <Button variant="outlined" disabled={!props.newCategoryTitle.trim() || props.categoryDuplicate} onClick={props.onCreateCategory}>
            Добавить категорию
          </Button>

          <Autocomplete
            freeSolo
            options={props.producerSuggestions}
            inputValue={props.newProducerTitle}
            onInputChange={(_, value) => props.onProducerTitleChange(value)}
            renderInput={(params) => (
              <TextField
                {...params}
                size="small"
                label="Новый производитель"
                helperText={props.producerDuplicate ? "Производитель с таким названием уже существует." : " "}
                error={props.producerDuplicate}
              />
            )}
          />
          <Button variant="outlined" disabled={!props.newProducerTitle.trim() || props.producerDuplicate} onClick={props.onCreateProducer}>
            Добавить производителя
          </Button>

          <Autocomplete
            freeSolo
            options={props.gradeSuggestions}
            inputValue={props.newGradeTitle}
            onInputChange={(_, value) => props.onGradeTitleChange(value)}
            renderInput={(params) => (
              <TextField
                {...params}
                size="small"
                label="Новый сорт"
                helperText={props.gradeDuplicate ? "Сорт с таким названием уже существует." : " "}
                error={props.gradeDuplicate}
              />
            )}
          />
          <Button variant="outlined" disabled={!props.newGradeTitle.trim() || props.gradeDuplicate} onClick={props.onCreateGrade}>
            Добавить сорт
          </Button>
        </Stack>
      </CardContent>
    </Card>
  );
}
