import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { AppHeader } from "@/shared/components/AppHeader";
import { useState } from "react";
import { z } from "zod";
// import { AppHeader } from "@/shared/components/AppHeader";

const loginSchema = z.object({
  email: z
    .string()
    .min(1, "Username is required."),

  password: z 
    .string()
    .min(8, "Password must be at least 8 characters.")
});
export function LoginPage() {
  const [username, setUsername] = useState<string>();
  const [password, setPassword] = useState<string>();
  const [errors, setErrors] = useState<{
    username?: string;
    password?: string;
  }>({});

  const handleSubmit = () => {
    const result = loginSchema.safeParse({
      username,
      password,
    });

    if (!result.success) {
      const fieldErrors: {
        username?: string;
        password?: string;
      } = {};

      result.error.issues.forEach((issue) => {
        const fieldName = issue.path[0] as "username" | "password";

        fieldErrors[fieldName] = issue.message;
      });

      setErrors(fieldErrors);

      return;
    }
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
              <Label htmlFor="username">Username</Label>
              <Input id="username" placeholder="Username" className="w-2xs" 
                  value={username}
                  onChange={(e) => setUsername(e.target.value)}/>
            </div>

            <div className="flex justify-between items-center">
              <Label htmlFor="password">Password</Label>
              <Input id="password" placeholder="Password" className="w-2xs" type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}/>
            </div>
            {errors.password && (
              <p className="text-red-500 text-sm">
                {errors.password}
              </p>
            )}

            <div className="flex justify-end">
              <Button className="w-20"
                      onClick={handleSubmit}>Create</Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
