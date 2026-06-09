import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { toast } from "sonner";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import { Spinner } from "@/components/ui/spinner";
import { Textarea } from "@/components/ui/textarea";
import { CategorySelect } from "@/features/categories/components/CategorySelect";
import { AppLabel } from "@/shared/components/AppLabel";
import { AppPage } from "@/shared/components/AppPage";
import { DateFilter } from "@/shared/components/DateFilter";

import { useCreateAsset } from "./hooks/useCreateAsset";
import {
  createAssetSchema,
  type CreateAssetFormValues,
} from "./schemas/asset.schema";

type CreateAssetFormErrors = Partial<
  Record<keyof CreateAssetFormValues, string>
>;

export function CreateAssetPage() {
  const navigate = useNavigate();
  const { mutate: createAsset, isPending, isSuccess } = useCreateAsset();

  const [form, setForm] = useState<CreateAssetFormValues>({
    name: "",
    categoryId: "",
    specification: "",
    installedDate: undefined as unknown as Date,
    state: "Available",
  });

  const [errors, setErrors] = useState<CreateAssetFormErrors>({});

  const isFormComplete =
    form.name.trim() !== "" &&
    form.categoryId !== "" &&
    form.specification.trim() !== "" &&
    form.installedDate !== undefined;

  const isSaveDisabled =
    !isFormComplete ||
    isPending ||
    isSuccess ||
    Object.values(errors).some(Boolean);

  function validate(): boolean {
    const result = createAssetSchema.safeParse(form);
    if (!result.success) {
      const next: CreateAssetFormErrors = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof CreateAssetFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }

  function handleChange<K extends keyof CreateAssetFormValues>(
    field: K,
    value: CreateAssetFormValues[K],
  ) {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => ({ ...prev, [field]: undefined }));
  }

  function handleSubmit() {
    if (!validate()) return;

    createAsset(form, {
      onSuccess: (newAsset) => {
        toast.success("Asset created successfully.");
        navigate("/assets", { state: { newAsset } });
      },
      onError: () => {
        toast.error("Failed to create asset. Please try again.");
      },
    });
  }

  return (
    <AppPage title="Create New Asset" className="px-10 py-12 max-w-2xl">
      <h2 className="text-xl font-semibold text-primary mb-6">
        Create New Asset
      </h2>

      <div className="grid gap-5">
        {/* Name */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="name" className="sm:pt-2" isRequired>
            Name
          </AppLabel>
          <div className="grid gap-1">
            <Input
              id="name"
              value={form.name}
              onChange={(e) => handleChange("name", e.target.value)}
              maxLength={50}
            />
            {errors.name && (
              <p className="text-xs text-destructive">{errors.name}</p>
            )}
          </div>
        </div>

        {/* Category */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="category" className="sm:pt-2" isRequired>
            Category
          </AppLabel>
          <CategorySelect
            id="category"
            value={form.categoryId}
            onChange={(id) => handleChange("categoryId", id)}
            error={errors.categoryId}
          />
        </div>

        {/* Specification */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="specification" className="sm:pt-2" isRequired>
            Specification
          </AppLabel>
          <div className="grid gap-1">
            <Textarea
              id="specification"
              value={form.specification}
              onChange={(e) => handleChange("specification", e.target.value)}
              rows={4}
              className="resize-none"
              maxLength={500}
            />
            {errors.specification && (
              <p className="text-xs text-destructive">{errors.specification}</p>
            )}
          </div>
        </div>

        {/* Installed Date */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="installedDate" className="sm:pt-2" isRequired>
            Installed Date
          </AppLabel>
          <div className="grid gap-1">
            <DateFilter
              id="installedDate"
              placeholder="dd/MM/yyyy"
              value={form.installedDate}
              onChange={(date) => handleChange("installedDate", date!)}
              className="w-full"
            />
            {errors.installedDate && (
              <p className="text-xs text-destructive">{errors.installedDate}</p>
            )}
          </div>
        </div>

        {/* State */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="state" className="sm:pt-2" isRequired>
            State
          </AppLabel>
          <div className="grid gap-1">
            <RadioGroup
              id="state"
              value={form.state}
              onValueChange={(val) =>
                handleChange("state", val as CreateAssetFormValues["state"])
              }
              className="flex flex-col gap-2"
            >
              <div className="flex items-center gap-2">
                <RadioGroupItem id="available" value="Available" />
                <Label
                  htmlFor="available"
                  className="cursor-pointer font-normal"
                >
                  Available
                </Label>
              </div>
              <div className="flex items-center gap-2">
                <RadioGroupItem id="notAvailable" value="NotAvailable" />
                <Label
                  htmlFor="notAvailable"
                  className="cursor-pointer font-normal"
                >
                  Not available
                </Label>
              </div>
            </RadioGroup>
            {errors.state && (
              <p className="text-xs text-destructive">{errors.state}</p>
            )}
          </div>
        </div>

        {/* Actions */}
        <div className="flex justify-end gap-3 pt-2">
          <Button onClick={handleSubmit} disabled={isSaveDisabled}>
            {isPending && <Spinner />}
            Save
          </Button>
          <Button
            variant="outline"
            onClick={() => navigate("/assets")}
            disabled={isPending}
          >
            Cancel
          </Button>
        </div>
      </div>
    </AppPage>
  );
}
