import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { AppHeader } from "@/shared/components/AppHeader";
import { useState } from "react";
import { loginSchema } from "@/features/auth/schemas/auth.schema"
import type { SignInRequest } from "./types/auth.types";
import { toast } from "sonner";
import { useNavigate } from "react-router-dom";
import { useLogin } from "./hooks/useLogin";
import { Spinner } from "@/components/ui/spinner";
import { useAuthContext } from "@/hooks/useAuthContext";
// import { AppHeader } from "@/shared/components/AppHeader";
export function LoginPage() {
  const navigate = useNavigate();
  const { login } = useAuthContext();
  const { mutate: loginSubmit, isPending } = useLogin();
  const [loginForm, setLoginForm] = useState<SignInRequest>({
    username: "",
    password: ""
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
  function handleChange<K extends keyof SignInRequest>(
    field: K,
    value: SignInRequest[K]
  ) {
    setLoginForm((prev: SignInRequest) => ({ ...prev, [field]: value}));

    setErrors((prev: Partial<Record<keyof SignInRequest, string>>) => ({
      ...prev,
      [field]: undefined,
    }));
  }

  const handleSubmit = () => {
    if (!validate()) return;
    loginSubmit(loginForm, {
      onSuccess: (data) => {
        login(data.data);
        navigate("/");
      },
      onError: () => {
        toast.error("Wrong username or password. Please try again.");
      },
    });
  }

  return (
    <div className="bg-background">
      <AppHeader
          title={"Login"}
          username={""}
        />

    <div className="h-[calc(100vh-68px)] flex items-center justify-center p-6">
        <Card className="w-120">
          <CardHeader>
            <CardTitle className="flex items-center justify-center">Welcome to Online Management System</CardTitle>
          </CardHeader>
          <CardContent className="grid max-w-2xl gap-5">
            <div className="flex justify-between items-center">
              <Label htmlFor="username">
                Username<span className="text-destructive">*</span>
              </Label>
              <Input id="username" placeholder="Username" className="w-2xs" 
                  value={loginForm.username}
                  required
                  onChange={(e) => 
                    handleChange("username", e.target.value)
                  }/>
            </div>
            {errors.username && (
              <p className="text-s text-destructive">{errors.username}</p>
            )}

            <div className="flex justify-between items-center">
              <Label htmlFor="password">
                Password<span className="text-destructive">*</span>
                </Label>
              <Input id="password" placeholder="Password" className="w-2xs" type="password"
                  value={loginForm.password}
                  required
                  onChange={(e) => 
                    handleChange("password", e.target.value)
                  }/>
            </div>
            {errors.password && (
              <p className="text-s text-destructive">{errors.password}</p>
            )}

            <div className="flex justify-end">
              <Button className="w-20"
                      onClick={handleSubmit}>
                        {isPending && <Spinner />}
                        Login
                      </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
