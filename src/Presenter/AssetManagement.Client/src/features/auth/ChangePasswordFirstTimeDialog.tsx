import z from "zod";
import { changePasswordFirstTimeSchema } from "./schemas/auth.schema";
import { useState } from "react";
// import apiClient from "@/api/client";
import { Dialog, DialogContent, DialogHeader, DialogTitle } from "@/components/ui/dialog";
import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Eye, EyeOff } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";
import { authApi } from "./api/auth.api";
import { useAuthContext } from "@/hooks/useAuthContext";

type ChangePasswordFirstTimeFormValues = z.infer<typeof changePasswordFirstTimeSchema>;
type ChangePasswordFirstTimeErrors = Partial<
    Record<keyof ChangePasswordFirstTimeFormValues, string>
>;

const INITIAL_FORM: ChangePasswordFirstTimeFormValues = {
    newPassword: "",
};

type Step = "form" | "success";

type ChangePasswordFirstTimeDialogProps = {
    open: boolean;
    onOpenChange: (open: boolean) => void;
};

export function ChangePasswordFirstTimeDialog({
    open, 
    onOpenChange
}: ChangePasswordFirstTimeDialogProps) {
    const [step, setStep] = useState<Step>("form");
    const { setHasChangedPasswordFirstTime } = useAuthContext();
    const [isLoading, setIsLoading] = useState(false);
    const [showNew, setShowNew] = useState(false);
    const [form, setForm] = useState<ChangePasswordFirstTimeFormValues>(INITIAL_FORM);
    const [errors, setErrors] = useState<ChangePasswordFirstTimeErrors>({});

    function handleChange(field: keyof ChangePasswordFirstTimeFormValues, value: string) {
        setForm((prev) => ({ ...prev, [field]: value }));
        setErrors((prev) => ({ ...prev, [field]: undefined }));
    }

    function validate(): boolean {
        const result = changePasswordFirstTimeSchema.safeParse(form);
        if (!result.success) {
            const next: ChangePasswordFirstTimeErrors = {};
            for (const issue of result.error.issues) {
                const field = issue.path[0] as keyof ChangePasswordFirstTimeFormValues;
                if (!next[field]) next[field] = issue.message;
            }
            setErrors(next);
            return false;
        }
        setErrors({});
        return true;
    }

    function handleClose() {
        onOpenChange(false);
        setTimeout(() => {
            setStep("form");
            setForm(INITIAL_FORM);
            setErrors({});
            setShowNew(false);
        }, 200);
    }

    async function handleSave() {
        if (!validate()) return;
        setIsLoading(true);
        try {
            await authApi.changePasswordFirstTime({
                newPassword: form.newPassword
            });
            setHasChangedPasswordFirstTime();
            setStep("success");
        } catch (error: unknown) {
            const status = (error as any)?.response?.status;
            console.log(status);
            // if (status === 401) {
            //     setErrors({ oldPassword: "Password is incorrect" });
            // } else {
            //     setErrors({ oldPassword: "Something went wrong, please try again" });
            // }
        } finally {
            setIsLoading(false);
        }
    }

    return (
        <Dialog
            open={open}
            onOpenChange={() => {
            }}
            >
                <DialogContent showCloseButton={false} className="sm:max-w-md">
                    <DialogHeader>
                        <DialogTitle className="text-destructive">
                            Change password
                        </DialogTitle>
                    </DialogHeader>

                    {step === "form" ? (
                        <div className="grid gap-5 py-2">
                            <Label className="pt-2">This is the first time you logged in.</Label>
                            <Label className="pt-2">You have to change your password to continue.</Label>
                            {/* New Password */}
                            <div className="grid grid-cols-[120px_1fr] items-start gap-4">
                                <Label className="pt-2">
                                    New password<span className="text-destructive">*</span>
                                </Label>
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
                                    disabled={isLoading || !form.newPassword}
                                >
                                    {isLoading && <Spinner />}
                                    Save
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
    )
}