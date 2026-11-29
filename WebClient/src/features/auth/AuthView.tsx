import { useState } from "react";
import type { FormEvent } from "react";
import { Alert, Box, Button, Card, CardContent, Stack, TextField, Typography } from "@mui/material";
import { groceryApi } from "../../api/groceryApi";
import { ApiError } from "../../api/client";
import type { UserDto } from "../../types";

interface AuthViewProps {
  onAuthenticated: (user: UserDto) => void;
}

export function AuthView({ onAuthenticated }: AuthViewProps) {
  const [register, setRegister] = useState(false);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const submit = async (event: FormEvent) => {
    event.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const user = register
        ? await groceryApi.register({ email, password })
        : await groceryApi.login({ email, password });
      onAuthenticated(user);
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : "Не удалось войти.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box sx={{ minHeight: "100vh", display: "grid", placeItems: "center", bgcolor: "grey.100", p: 2 }}>
      <Card sx={{ width: "100%", maxWidth: 420 }}>
        <CardContent>
          <Stack spacing={2} component="form" onSubmit={submit}>
            <Typography variant="h5">{register ? "Регистрация" : "Вход"}</Typography>
            <Typography color="text.secondary">Управление продуктовыми магазинами</Typography>
            {error && <Alert severity="error">{error}</Alert>}
            <TextField label="Почта" type="email" required value={email} onChange={(event) => setEmail(event.target.value)} />
            <TextField label="Пароль" type="password" required slotProps={{ htmlInput: { minLength: 8 } }} value={password} onChange={(event) => setPassword(event.target.value)} />
            <Button variant="contained" type="submit" disabled={loading}>{register ? "Зарегистрироваться" : "Войти"}</Button>
            <Button onClick={() => { setRegister(!register); setError(null); }}>
              {register ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться"}
            </Button>
          </Stack>
        </CardContent>
      </Card>
    </Box>
  );
}
