import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { toast } from "sonner";
import { Eye, EyeOff } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Spinner } from "@/components/ui/spinner";
import { loginSchema } from "@/features/auth/schemas/auth.schema";
import { useAuthContext } from "@/hooks/useAuthContext";
import { AppCard } from "@/shared/components/AppCard";

import { useLogin } from "./hooks/useLogin";
import type { SignInRequest } from "./types/auth.types";
// import type { AxiosError } from "axios";
import type { ApiResponse } from "@/shared/types/api.types";

export function LoginPage() {
  const navigate = useNavigate();
  const { login } = useAuthContext();
  const { mutate: loginSubmit, isPending } = useLogin();
  const [showPassword, setShowPassword] = useState<boolean>(false);
  const [loginForm, setLoginForm] = useState<SignInRequest>({
    username: "",
    password: "",
  });
  const [errors, setErrors] = useState<{
    username?: string;
    password?: string;
  }>({});

  function validate(): boolean {
    const result = loginSchema.safeParse(loginForm);
    if (!result.success) {
      const next: Partial<Record<keyof SignInRequest, string>> = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof SignInRequest;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }
  function handleChange<K extends keyof SignInRequest>(field: K, value: SignInRequest[K]) {
    setLoginForm((prev: SignInRequest) => ({ ...prev, [field]: value }));

    setErrors((prev: Partial<Record<keyof SignInRequest, string>>) => ({
      ...prev,
      [field]: undefined,
    }));
  }
  function handleKeyDown(event: React.KeyboardEvent<HTMLInputElement>) {
    if (event.key === "Enter") {
      event.preventDefault();
      handleSubmit();
    }
  }

  const handleSubmit = () => {
    if (!validate()) return;
    loginSubmit(loginForm, {
      onSuccess: (data) => {
        login(data.data);
        navigate("/");
      },
      onError: (error) => {
        const response = error.response?.data as ApiResponse<null>;
        toast.error(response?.message);
      },
    });
  };

  return (
    <div className="flex items-center justify-center">
      <AppCard
        title="Welcome to Online Asset Management"
        className="justify-center w-[calc(100vw-2rem)] sm:w-md">
        <div className="grid max-w-2xl gap-5">
          <div className="grid grid-cols-[120px_1fr] items-center">
            <Label htmlFor="username">
              Username<span className="text-destructive">*</span>
            </Label>
            <Input
              id="username"
              placeholder="Username"
              value={loginForm.username}
              required
              onChange={(e) => handleChange("username", e.target.value)}
              onKeyDown={handleKeyDown}
            />
          </div>
          {errors.username && <p className="text-s text-destructive">{errors.username}</p>}

          <div className="grid grid-cols-[120px_1fr] items-center">
            <Label htmlFor="password">
              Password<span className="text-destructive">*</span>
            </Label>
            <div className="relative">
              <Input
                id="password"
                placeholder="Password"
                className="pr-10"
                type={showPassword ? "text" : "password"}
                value={loginForm.password}
                required
                onChange={(e) => handleChange("password", e.target.value)}
                onKeyDown={handleKeyDown}
              />
              <button
                type="button"
                onClick={() => setShowPassword((v) => !v)}
                className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground">
                {showPassword ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
              </button>
            </div>
          </div>
          {errors.password && <p className="text-s text-destructive">{errors.password}</p>}

          <div className="flex justify-end">
            <Button
              className="w-20"
              onClick={handleSubmit}
              disabled={isPending || !loginForm.username || !loginForm.password}>
              {isPending && <Spinner />}
              Login
            </Button>
          </div>
        </div>
      </AppCard>
    </div>
  );
}
