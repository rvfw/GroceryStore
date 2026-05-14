import { Alert, Button, Card, CardContent, Stack, TextField, Typography } from "@mui/material";
import type { GroupDto } from "../../../types";

interface GroupsCardProps {
  canUseStoreScopedFeatures: boolean;
  groupTitle: string;
  isDuplicateGroupTitle: boolean;
  groups: GroupDto[];
  onGroupTitleChange: (value: string) => void;
  onCreateGroup: () => void;
}

export function GroupsCard(props: GroupsCardProps) {
  return (
    <Card>
      <CardContent>
        <Stack spacing={1.5}>
          <Typography variant="h6">Отделы</Typography>
          <TextField
            size="small"
            label="Название отдела"
            disabled={!props.canUseStoreScopedFeatures}
            value={props.groupTitle}
            error={props.isDuplicateGroupTitle}
            helperText={props.isDuplicateGroupTitle ? "Отдел с таким названием уже существует." : " "}
            onChange={(event) => props.onGroupTitleChange(event.target.value)}
          />
          <Button
            variant="outlined"
            onClick={props.onCreateGroup}
            disabled={!props.canUseStoreScopedFeatures || !props.groupTitle.trim() || props.isDuplicateGroupTitle}
          >
            Добавить отдел
          </Button>
          {!props.canUseStoreScopedFeatures && <Alert severity="info">Выберите магазин, чтобы работать с отделами.</Alert>}
          {props.groups.map((group) => (
            <Typography key={group.id} variant="body2">
              {group.title}
            </Typography>
          ))}
        </Stack>
      </CardContent>
    </Card>
  );
}
