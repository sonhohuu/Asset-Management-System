import { useEffect, useState } from "react";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { toast } from "sonner";
import { parse } from "date-fns";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Spinner } from "@/components/ui/spinner";
import { DateFilter } from "@/shared/components/DateFilter";
import { AppLabel } from "@/shared/components/AppLabel";

import { useEditUser } from "./hooks/useEditUser";
import { useGetUser } from "./hooks/useGetUser";
import { editUserSchema } from "./schemas/user.schema";
import type { EditUserFormValues } from "./schemas/user.schema";
import type { UserQueryState } from "./types/user.types";

export function EditUserPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const returnState = (
    location.state as { returnState?: UserQueryState } | null
  )?.returnState;

  const { data: user, isPending: isLoading } = useGetUser(id!);
  const { mutate: editUser, isPending, isSuccess } = useEditUser();

  const [form, setForm] = useState<EditUserFormValues>({
    dateOfBirth: undefined as unknown as Date,
    gender: "Female",
    joinedDate: undefined as unknown as Date,
    type: "",
  });

  type EditUserFormErrors = {
    dateOfBirth?: string;
    gender?: string;
    joinedDate?: string;
    type?: string;
  };

  const [errors, setErrors] = useState<EditUserFormErrors>({});

  useEffect(() => {
    if (!user) return;

    const dob = parse(user.dateOfBirth, "dd/MM/yyyy", new Date());
    const jd = parse(user.joinedDate, "dd/MM/yyyy", new Date());

    setForm({
      dateOfBirth: dob,
      gender: user.gender,
      joinedDate: jd,
      type: user.type,
    });
  }, [user]);

  const isFormComplete =
    form.dateOfBirth !== undefined &&
    form.joinedDate !== undefined &&
    form.type !== "";

  const isSaveDisabled =
    !isFormComplete ||
    isPending ||
    isSuccess ||
    Object.values(errors).some(Boolean);

  function validate(): boolean {
    const result = editUserSchema.safeParse(form);
    if (!result.success) {
      const next: Partial<Record<keyof EditUserFormValues, string>> = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof EditUserFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }

  function handleChange<K extends keyof EditUserFormValues>(
    field: K,
    value: EditUserFormValues[K],
  ) {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => ({ ...prev, [field]: undefined }));
  }

  function handleSubmit() {
    if (!validate()) return;

    editUser(
      { id: id!, values: form },
      {
        onSuccess: () => {
          toast.success("User updated successfully.");
          navigate("/users", {
            state: {
              returnState: {
                ...(returnState ?? {}),
                sortBy: "lastModifiedDate",
                sortDir: "desc",
                page: 1,
              },
            },
          });
        },
        onError: () => {
          toast.error("Failed to update user. Please try again.");
        },
      },
    );
  }

  if (isLoading) {
    return (
      <div className="flex items-center justify-center p-8">
        <Spinner />
      </div>
    );
  }

  return (
    <>
      <title>Edit User – Online Asset Management</title>

      <div className="p-4 sm:p-8 max-w-2xl">
        <h2 className="text-xl font-semibold text-primary mb-6">Edit User</h2>

        <div className="grid gap-5">
          {/* First Name - readonly */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2">First Name</AppLabel>
            <Input value={user?.firstName ?? ""} disabled />
          </div>

          {/* Last Name - readonly */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2">Last Name</AppLabel>
            <Input value={user?.lastName ?? ""} disabled />
          </div>

          {/* Date of Birth */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              Date of Birth
            </AppLabel>
            <div className="grid gap-1">
              <DateFilter
                placeholder="dd/MM/yyyy"
                value={form.dateOfBirth}
                onChange={(date) => handleChange("dateOfBirth", date!)}
                className="w-full"
              />
              {errors.dateOfBirth && (
                <p className="text-xs text-destructive">{errors.dateOfBirth}</p>
              )}
            </div>
          </div>

          {/* Gender */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start sm:items-center gap-1 sm:gap-4">
            <AppLabel isRequired>Gender</AppLabel>
            <RadioGroup
              value={form.gender}
              onValueChange={(val) =>
                handleChange("gender", val as EditUserFormValues["gender"])
              }
              className="flex gap-6"
            >
              <div className="flex items-center gap-2">
                <RadioGroupItem id="female" value="Female" />
                <Label htmlFor="female" className="cursor-pointer font-normal">
                  Female
                </Label>
              </div>
              <div className="flex items-center gap-2">
                <RadioGroupItem id="male" value="Male" />
                <Label htmlFor="male" className="cursor-pointer font-normal">
                  Male
                </Label>
              </div>
            </RadioGroup>
          </div>

          {/* Joined Date */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              Joined Date
            </AppLabel>
            <div className="grid gap-1">
              <DateFilter
                placeholder="dd/MM/yyyy"
                value={form.joinedDate}
                onChange={(date) => handleChange("joinedDate", date!)}
                className="w-full"
              />
              {errors.joinedDate && (
                <p className="text-xs text-destructive">{errors.joinedDate}</p>
              )}
            </div>
          </div>

          {/* Type */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              Type
            </AppLabel>
            <Select
              value={form.type}
              onValueChange={(val) => val && handleChange("type", val)}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Select type" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="Admin">Admin</SelectItem>
                <SelectItem value="Staff">Staff</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Actions */}
          <div className="flex flex-col-reverse sm:flex-row justify-end gap-3 pt-2">
            <Button onClick={handleSubmit} disabled={isSaveDisabled}>
              {isPending && <Spinner />}
              Save
            </Button>
            <Button
              variant="outline"
              onClick={() => navigate("/users", { state: { returnState } })}
              disabled={isPending}
            >
              Cancel
            </Button>
          </div>
        </div>
      </div>
    </>
  );
}
