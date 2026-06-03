// src/features/users/pages/CreateUserPage.tsx

import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { toast } from "sonner";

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

import { useCreateUser } from "./hooks/useCreateUser";
import type { CreateUserFormValues } from "./types/user.types";
import { createUserSchema } from "./schemas/user.schema";
import { AppLabel } from "@/shared/components/AppLabel";

export function CreateUserPage() {
  const navigate = useNavigate();
  const { mutate: createUser, isPending, isSuccess } = useCreateUser();

  const [form, setForm] = useState<CreateUserFormValues>({
    firstName: "",
    lastName: "",
    dateOfBirth: undefined,
    gender: "Female",
    joinedDate: undefined,
    type: "",
  });

  const [errors, setErrors] = useState<
    Partial<Record<keyof CreateUserFormValues, string>>
  >({});

  const isFormComplete =
    form.firstName.trim() !== "" &&
    form.lastName.trim() !== "" &&
    form.dateOfBirth !== undefined &&
    form.joinedDate !== undefined &&
    form.type !== "";

  const isSaveDisabled =
    !isFormComplete || isPending || Object.values(errors).some(Boolean);

  // Thay validate() cũ bằng:
  function validate(): boolean {
    const result = createUserSchema.safeParse(form);
    if (!result.success) {
      const next: Partial<Record<keyof CreateUserFormValues, string>> = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof CreateUserFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }

  function handleChange<K extends keyof CreateUserFormValues>(
    field: K,
    value: CreateUserFormValues[K],
  ) {
    setForm((prev: CreateUserFormValues) => ({ ...prev, [field]: value }));
    setErrors((prev: Partial<Record<keyof CreateUserFormValues, string>>) => ({
      ...prev,
      [field]: undefined,
    }));
  }

  function handleSubmit() {
    if (!validate()) return;

    createUser(form, {
      onSuccess: () => {
        toast.success("User created successfully.");
        navigate("/users", {
          state: { sortBy: "staffCode", sortDir: "desc" },
        });
      },
      onError: () => {
        toast.error("Failed to create user. Please try again.");
      },
    });
  }

  return (
    <>
      <title>Create New User – Online Asset Management</title>

      <div className="p-4 sm:p-8 max-w-2xl">
        <h2 className="text-xl font-semibold text-primary mb-6">
          Create New User
        </h2>

        <div className="grid gap-5">
          {/* First Name */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel htmlFor="firstName" className="sm:pt-2" isRequired>
              First Name
            </AppLabel>
            <div className="grid gap-1">
              <Input
                id="firstName"
                value={form.firstName}
                onChange={(e) => handleChange("firstName", e.target.value)}
                placeholder="Enter first name"
                maxLength={50}
              />
              {errors.firstName && (
                <p className="text-xs text-destructive">{errors.firstName}</p>
              )}
            </div>
          </div>

          {/* Last Name */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel htmlFor="lastName" className="sm:pt-2" isRequired>
              Last Name
            </AppLabel>
            <div className="grid gap-1">
              <Input
                id="lastName"
                value={form.lastName}
                onChange={(e) => handleChange("lastName", e.target.value)}
                placeholder="Enter last name"
                maxLength={50}
              />
              {errors.lastName && (
                <p className="text-xs text-destructive">{errors.lastName}</p>
              )}
            </div>
          </div>

          {/* Date of Birth */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel htmlFor="dateOfBirth" className="sm:pt-2" isRequired>
              Date of Birth
            </AppLabel>
            <div className="grid gap-1">
              <DateFilter
                placeholder="dd/MM/yyyy"
                value={form.dateOfBirth}
                onChange={(date) => handleChange("dateOfBirth", date)}
                className="w-full"
              />
              {errors.dateOfBirth && (
                <p className="text-xs text-destructive">{errors.dateOfBirth}</p>
              )}
            </div>
          </div>

          {/* Gender */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start sm:items-center gap-1 sm:gap-4">
            <AppLabel htmlFor="gender" className="sm:pt-2" isRequired>
              Gender
            </AppLabel>
            <RadioGroup
              value={form.gender}
              onValueChange={(val) =>
                handleChange("gender", val as CreateUserFormValues["gender"])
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
            <AppLabel htmlFor="joinedDate" className="sm:pt-2" isRequired>
              Joined Date
            </AppLabel>
            <div className="grid gap-1">
              <DateFilter
                placeholder="dd/MM/yyyy"
                value={form.joinedDate}
                onChange={(date) => handleChange("joinedDate", date)}
                className="w-full"
              />
              {errors.joinedDate && (
                <p className="text-xs text-destructive">{errors.joinedDate}</p>
              )}
            </div>
          </div>

          {/* Type */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel htmlFor="type" className="sm:pt-2" isRequired>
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
            <Button
              onClick={handleSubmit}
              disabled={isSaveDisabled || isSuccess}
            >
              {isPending && <Spinner />}
              Save
            </Button>
            <Button
              variant="outline"
              onClick={() => navigate("/users")}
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
