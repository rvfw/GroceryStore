import { useEffect, useState } from "react";
import { Alert, Button, Card, CardContent, MenuItem, Stack, TextField, Typography } from "@mui/material";
import { groceryApi } from "../../../api/groceryApi";
import { ApiError } from "../../../api/client";
import type { StoreMemberDto, StoreRole } from "../../../types";

interface StoreMembersCardProps {
  storeId: number;
  role: StoreRole;
  onOwnerChanged: () => void;
}

const roleLabels: Record<StoreRole, string> = {
  Owner: "Владелец",
  Admin: "Администратор",
  Manager: "Менеджер",
  Accountant: "Бухгалтер",
};

export function StoreMembersCard({ storeId, role, onOwnerChanged }: StoreMembersCardProps) {
  const [members, setMembers] = useState<StoreMemberDto[]>([]);
  const [email, setEmail] = useState("");
  const [newRole, setNewRole] = useState<Exclude<StoreRole, "Owner">>("Manager");
  const [ownerEmail, setOwnerEmail] = useState("");
  const [error, setError] = useState<string | null>(null);

  const load = async () => setMembers(await groceryApi.getMembers(storeId));

  useEffect(() => {
    void load().catch((cause: unknown) => setError(cause instanceof ApiError ? cause.message : "Не удалось загрузить сотрудников."));
  }, [storeId]);

  const assign = async () => {
    try {
      setError(null);
      await groceryApi.assignRole(storeId, { email: email.trim(), role: newRole });
      setEmail("");
      await load();
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Не удалось назначить роль.");
    }
  };

  const remove = async (userId: number) => {
    try {
      setError(null);
      await groceryApi.removeRole(storeId, userId);
      await load();
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Не удалось удалить роль.");
    }
  };

  const transfer = async () => {
    if (!window.confirm(`Передать права владельца пользователю ${ownerEmail}?`)) return;
    try {
      setError(null);
      await groceryApi.transferOwner(storeId, { email: ownerEmail.trim() });
      onOwnerChanged();
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Не удалось сменить владельца.");
    }
  };

  return (
    <Card>
      <CardContent>
        <Stack spacing={2}>
          <Typography variant="h6">Доступ к магазину</Typography>
          {error && <Alert severity="error">{error}</Alert>}
          {members.map((member) => (
            <Stack key={member.userId} direction="row" spacing={1} sx={{ alignItems: "center", justifyContent: "space-between" }}>
              <Typography>{member.email} — {roleLabels[member.role]}</Typography>
              {member.role !== "Owner" && <Button onClick={() => void remove(member.userId)}>Удалить</Button>}
            </Stack>
          ))}
          <Typography variant="subtitle1">Назначить роль по почте</Typography>
          <TextField label="Почта зарегистрированного пользователя" type="email" value={email} onChange={(event) => setEmail(event.target.value)} />
          <TextField select label="Роль" value={newRole} onChange={(event) => setNewRole(event.target.value as Exclude<StoreRole, "Owner">)}>
            <MenuItem value="Admin">Администратор</MenuItem>
            <MenuItem value="Manager">Менеджер</MenuItem>
            <MenuItem value="Accountant">Бухгалтер</MenuItem>
          </TextField>
          <Button variant="contained" disabled={!email.trim()} onClick={() => void assign()}>Назначить</Button>
          {role === "Owner" && (
            <>
              <Typography variant="subtitle1">Передать владение</Typography>
              <TextField label="Почта нового владельца" type="email" value={ownerEmail} onChange={(event) => setOwnerEmail(event.target.value)} />
              <Button color="warning" disabled={!ownerEmail.trim()} onClick={() => void transfer()}>Передать права владельца</Button>
            </>
          )}
        </Stack>
      </CardContent>
    </Card>
  );
}
