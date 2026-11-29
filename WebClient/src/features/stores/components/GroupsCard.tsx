import { Alert, Button, Card, CardContent, Stack, TextField, Typography } from "@mui/material";
import type { GroupDto } from "../../../types";

interface GroupsCardProps {
  canUseStoreScopedFeatures: boolean;
  readOnly?: boolean;
  groupTitle: string;
  isDuplicateGroupTitle: boolean;
  isGroupTitleInvalid: boolean;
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
            error={props.isDuplicateGroupTitle || props.isGroupTitleInvalid}
            helperText={
              props.isDuplicateGroupTitle
                ? "Отдел с таким названием уже существует."
                : props.isGroupTitleInvalid
                  ? "Минимум 4 символа (максимум 255)."
                  : " "
            }
            onChange={(event) => props.onGroupTitleChange(event.target.value)}
          />
          <Button
            variant="outlined"
            onClick={props.onCreateGroup}
            disabled={
              !props.canUseStoreScopedFeatures || !props.groupTitle.trim() || props.isDuplicateGroupTitle || props.isGroupTitleInvalid
            }
          >
            Добавить отдел
          </Button>
          {!props.canUseStoreScopedFeatures && <Alert severity="info">{props.readOnly ? "У вас только права на просмотр." : "Выберите магазин, чтобы работать с отделами."}</Alert>}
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
