import { useState } from "react";
import { Eye, EyeOff } from "lucide-react";
import { z } from "zod";

import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Spinner } from "@/components/ui/spinner";
import { apiClient } from "@/api/client";

// ─── Schema ───────────────────────────────────────────────────────────────────

const changePasswordSchema = z.object({
  oldPassword: z.string().min(1, "Old password is required"),
  newPassword: z
    .string()
    .min(1, "New password is required")
    .min(8, "Password must be at least 8 characters")
    .regex(/[A-Z]/, "Password must contain at least one uppercase letter")
    .regex(/[a-z]/, "Password must contain at least one lowercase letter")
    .regex(
      /[^A-Za-z0-9]/,
      "Password must contain at least one special character",
    ),
});

type ChangePasswordFormValues = z.infer<typeof changePasswordSchema>;
type ChangePasswordErrors = Partial<
  Record<keyof ChangePasswordFormValues, string>
>;

const INITIAL_FORM: ChangePasswordFormValues = {
  oldPassword: "",
  newPassword: "",
};

type Step = "form" | "success";

// ─── Props ────────────────────────────────────────────────────────────────────

type ChangePasswordDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

// ─── Component ────────────────────────────────────────────────────────────────

export function ChangePasswordDialog({
  open,
  onOpenChange,
}: ChangePasswordDialogProps) {
  const [step, setStep] = useState<Step>("form");
  const [isLoading, setIsLoading] = useState(false);
  const [showOld, setShowOld] = useState(false);
  const [showNew, setShowNew] = useState(false);
  const [form, setForm] = useState<ChangePasswordFormValues>(INITIAL_FORM);
  const [errors, setErrors] = useState<ChangePasswordErrors>({});

  function handleChange(field: keyof ChangePasswordFormValues, value: string) {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => ({ ...prev, [field]: undefined }));
  }

  function validate(): boolean {
    const result = changePasswordSchema.safeParse(form);
    if (!result.success) {
      const next: ChangePasswordErrors = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof ChangePasswordFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }

  async function handleSave() {
    if (!validate()) return;
    setIsLoading(true);
    try {
      await apiClient.post("/auth/change-password", {
        oldPassword: form.oldPassword,
        newPassword: form.newPassword,
      });
      setStep("success");
    } catch (error: unknown) {
      const status = (error as any)?.response?.status;
      if (status === 401 || status === 400) {
        setErrors({ oldPassword: "Password is incorrect" });
      } else {
        setErrors({ oldPassword: "Something went wrong, please try again" });
      }
    } finally {
      setIsLoading(false);
    }
  }

  function handleClose() {
    onOpenChange(false);
    setTimeout(() => {
      setStep("form");
      setForm(INITIAL_FORM);
      setErrors({});
      setShowOld(false);
      setShowNew(false);
    }, 200);
  }

  return (
    <Dialog
      open={open}
      onOpenChange={(val) => {
        if (!val) handleClose();
      }}
    >
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle className="text-destructive">
            Change password
          </DialogTitle>
        </DialogHeader>

        {step === "form" ? (
          <div className="grid gap-5 py-2">
            {/* Old Password */}
            <div className="grid grid-cols-[120px_1fr] items-start gap-4">
              <Label className="pt-2">Old password</Label>
              <div className="grid gap-1">
                <div className="relative">
                  <Input
                    type={showOld ? "text" : "password"}
                    value={form.oldPassword}
                    onChange={(e) =>
                      handleChange("oldPassword", e.target.value)
                    }
                    className="pr-10"
                  />
                  <button
                    type="button"
                    onClick={() => setShowOld((v) => !v)}
                    className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground"
                  >
                    {showOld ? (
                      <EyeOff className="size-4" />
                    ) : (
                      <Eye className="size-4" />
                    )}
                  </button>
                </div>
                {errors.oldPassword && (
                  <p className="text-xs text-destructive">
                    {errors.oldPassword}
                  </p>
                )}
              </div>
            </div>

            {/* New Password */}
            <div className="grid grid-cols-[120px_1fr] items-start gap-4">
              <Label className="pt-2">New password</Label>
              <div className="grid gap-1">
                <div className="relative">
                  <Input
                    type={showNew ? "text" : "password"}
                    value={form.newPassword}
                    onChange={(e) =>
                      handleChange("newPassword", e.target.value)
                    }
                    className="pr-10"
                  />
                  <button
                    type="button"
                    onClick={() => setShowNew((v) => !v)}
                    className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground"
                  >
                    {showNew ? (
                      <EyeOff className="size-4" />
                    ) : (
                      <Eye className="size-4" />
                    )}
                  </button>
                </div>
                {errors.newPassword && (
                  <p className="text-xs text-destructive">
                    {errors.newPassword}
                  </p>
                )}
              </div>
            </div>

            {/* Actions */}
            <div className="flex justify-end gap-3 pt-1">
              <Button
                onClick={handleSave}
                disabled={isLoading || !form.oldPassword || !form.newPassword}
              >
                {isLoading && <Spinner />}
                Save
              </Button>
              <Button
                variant="outline"
                onClick={handleClose}
                disabled={isLoading}
              >
                Cancel
              </Button>
            </div>
          </div>
        ) : (
          <div className="grid gap-6 py-4">
            <p className="text-center text-sm">
              Your password has been changed successfully!
            </p>
            <div className="flex justify-end">
              <Button variant="outline" onClick={handleClose}>
                Close
              </Button>
            </div>
          </div>
        )}
      </DialogContent>
    </Dialog>
  );
}