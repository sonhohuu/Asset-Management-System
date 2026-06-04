import { useEffect, useState } from "react";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { parse } from "date-fns";
import { toast } from "sonner";
import { ChevronDown } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import { Spinner } from "@/components/ui/spinner";
import { Textarea } from "@/components/ui/textarea";
import { DateFilter } from "@/shared/components/DateFilter";
import { AppLabel } from "@/shared/components/AppLabel";

import { useEditAsset } from "./hooks/useEditAsset";
import { useGetAsset } from "./hooks/useGetAsset";
import { editAssetSchema } from "./schemas/asset.schema";
import type { EditAssetFormValues } from "./schemas/asset.schema";
import type { AssetQueryState, AssetState } from "./types/asset.types";

const STATES: { value: AssetState; label: string }[] = [
  { value: "Available", label: "Available" },
  { value: "NotAvailable", label: "Not available" },
  { value: "WaitingForRecycling", label: "Waiting for recycling" },
  { value: "Recycled", label: "Recycled" },
];

type EditAssetFormErrors = Partial<Record<keyof EditAssetFormValues, string>>;

export function EditAssetPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const returnState = (
    location.state as { returnState?: AssetQueryState } | null
  )?.returnState;

  const { data: asset, isPending: isLoading } = useGetAsset(id!);
  const { mutate: editAsset, isPending, isSuccess } = useEditAsset();

  const [form, setForm] = useState<EditAssetFormValues>({
    name: "",
    specification: "",
    installedDate: undefined as unknown as Date,
    state: "Available",
  });

  const [errors, setErrors] = useState<EditAssetFormErrors>({});

  useEffect(() => {
    if (!asset) return;
    setForm({
      name: asset.assetName,
      specification: asset.specification,
      installedDate: parse(asset.installedDate, "dd/MM/yyyy", new Date()),
      state: asset.state,
    });
  }, [asset]);

  const isFormComplete =
    form.name.trim() !== "" &&
    form.specification.trim() !== "" &&
    form.installedDate !== undefined;

  const isSaveDisabled =
    !isFormComplete ||
    isPending ||
    isSuccess ||
    Object.values(errors).some(Boolean);

  function validate(): boolean {
    const result = editAssetSchema.safeParse(form);
    if (!result.success) {
      const next: EditAssetFormErrors = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof EditAssetFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }

  function handleChange<K extends keyof EditAssetFormValues>(
    field: K,
    value: EditAssetFormValues[K],
  ) {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => ({ ...prev, [field]: undefined }));
  }

  function handleSubmit() {
    if (!validate()) return;

    editAsset(
      { id: id!, values: form },
      {
        onSuccess: () => {
          toast.success("Asset updated successfully.");
          navigate("/assets", {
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
          toast.error("Failed to update asset. Please try again.");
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
      <title>Edit Asset – Online Asset Management</title>

      <div className="p-4 sm:p-8 max-w-2xl">
        <h2 className="text-xl font-semibold text-primary mb-6">Edit Asset</h2>

        <div className="grid gap-5">
          {/* Name */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              Name
            </AppLabel>
            <div className="grid gap-1">
              <Input
                value={form.name}
                onChange={(e) => handleChange("name", e.target.value)}
              />
              {errors.name && (
                <p className="text-xs text-destructive">{errors.name}</p>
              )}
            </div>
          </div>

          {/* Category - readonly */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2">Category</AppLabel>
            <div className="relative">
              <Input
                value={asset?.categoryName ?? ""}
                disabled
                className="pr-10"
              />
              <ChevronDown className="pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            </div>
          </div>

          {/* Specification */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              Specification
            </AppLabel>
            <div className="grid gap-1">
              <Textarea
                value={form.specification}
                onChange={(e) => handleChange("specification", e.target.value)}
                rows={4}
                className="resize-none"
              />
              {errors.specification && (
                <p className="text-xs text-destructive">
                  {errors.specification}
                </p>
              )}
            </div>
          </div>

          {/* Installed Date */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              Installed Date
            </AppLabel>
            <div className="grid gap-1">
              <DateFilter
                placeholder="dd/MM/yyyy"
                value={form.installedDate}
                onChange={(date) => handleChange("installedDate", date!)}
                className="w-full"
              />
              {errors.installedDate && (
                <p className="text-xs text-destructive">
                  {errors.installedDate}
                </p>
              )}
            </div>
          </div>

          {/* State */}
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel className="sm:pt-2" isRequired>
              State
            </AppLabel>
            <div className="grid gap-1">
              <RadioGroup
                value={form.state}
                onValueChange={(val) =>
                  handleChange("state", val as AssetState)
                }
                className="flex flex-col gap-2"
              >
                {STATES.map(({ value, label }) => (
                  <div key={value} className="flex items-center gap-2">
                    <RadioGroupItem id={value} value={value} />
                    <Label
                      htmlFor={value}
                      className="cursor-pointer font-normal"
                    >
                      {label}
                    </Label>
                  </div>
                ))}
              </RadioGroup>
              {errors.state && (
                <p className="text-xs text-destructive">{errors.state}</p>
              )}
            </div>
          </div>

          {/* Actions */}
          <div className="flex flex-col-reverse sm:flex-row justify-end gap-3 pt-2">
            <Button onClick={handleSubmit} disabled={isSaveDisabled}>
              {isPending && <Spinner />}
              Save
            </Button>
            <Button
              variant="outline"
              onClick={() => navigate("/assets", { state: { returnState } })}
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
