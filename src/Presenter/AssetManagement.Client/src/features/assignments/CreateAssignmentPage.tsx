import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { AppLabel } from "@/shared/components/AppLabel";
import { AppPage } from "@/shared/components/AppPage";
import { DateFilter } from "@/shared/components/DateFilter";
import { useEffect, useState } from "react";
import type { UserRow } from "../users/types/user.types";
import { SelectUserModal } from "@/features/assignments/components/SelectUserModal";
import { SelectAssetModal } from "@/features/assignments/components/SelectAssetModal";
import { Search } from "lucide-react";
import { Popover, PopoverTrigger } from "@/components/ui/popover";
import { ButtonGroup } from "@/components/ui/button-group";
import type { AssetListItem } from "../assets/types/asset.types";
import { createAssignmentSchema, type CreateAssignmentFormValues } from "./schemas/assignment.schema";
import { useNavigate } from "react-router-dom";
import { useCreateAssignment } from "./hooks/useCreateAssignment";
import { toast } from "sonner";

type CreateAssignmentFormErrors = Partial<
  Record<keyof CreateAssignmentFormValues, string>
>;

export function CreateAssignmentPage() {
  const [isSelectUserOpen, setIsSelectUserOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserRow | null>(null);

  const [isSelectAssetOpen, setIsSelectAssetOpen] = useState(false);
  const [selectedAsset, setSelectedAsset] = useState<AssetListItem | null>(null);

  const navigate = useNavigate();
  const { mutate: createAssignment, isPending, isSuccess } = useCreateAssignment();

  const [form, setForm] = useState<CreateAssignmentFormValues>({
    userId: "",
    assetId: "",
    assignedDate: undefined as unknown as Date,
    note: ""
  });

  useEffect(() => {
    
  }, [selectedUser]); 

  const [errors, setErrors] = useState<CreateAssignmentFormErrors>({});

  const isFormComplete =
    form.assetId.trim() !== "" &&
    form.userId.trim() !== "" &&
    form.note.trim() !== "" &&
    form.assignedDate !== undefined;

  const isSaveDisabled = 
    !isFormComplete || 
    isPending || 
    isSuccess ||
    Object.values(errors).some(Boolean);

  function validate(): boolean {
    const result = createAssignmentSchema.safeParse(form);
    if (!result.success) {
      const next: CreateAssignmentFormErrors = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof CreateAssignmentFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }
    setErrors({});
    return true;
  }

  function handleChange<K extends keyof CreateAssignmentFormValues>(
    field: K,
    value: CreateAssignmentFormValues[K]
  ) {
    setForm((prev) => ({ ...prev, [field]: value}));
    setErrors((prev) => ({ ...prev, [field]: undefined}));
  }

  function handleSubmit() {
    if (!validate()) return;

    createAssignment(form, {
      onSuccess: () => {
        toast.success("Assignment created successfully!");

        navigate("/assignments");
      },
      onError: () => {
        toast.error("Failed to create assignment. Please try again!");
      }
    })
  }

  return (
    <AppPage title="Create New Asset" className="px-10 py-12 max-w-2xl">
      <h2 className="text-xl font-semibold text-primary mb-6">Create New Assignment</h2>

      <div className="grid gap-5">
        {/* Select User */}
        <Popover open={isSelectUserOpen} onOpenChange={setIsSelectUserOpen}>
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel htmlFor="name" className="sm:pt-2" isRequired>
              User
            </AppLabel>
            <div className="grid gap-1">
              <form
                className="w-full sm:w-auto"
                onSubmit={(e) => {
                  e.preventDefault();
                }}>
                <PopoverTrigger
                  render={
                    <ButtonGroup className="w-full sm:w-auto">
                      <Input
                        value={selectedUser?.fullName ?? ""}
                        readOnly
                        className="h-9 w-full border-border bg-background px-3 shadow-none focus-visible:ring-0 sm:w-auto"
                      />
                      <Button type="button" variant="outline" aria-label="Search">
                        <Search />
                      </Button>
                    </ButtonGroup>
                  }
                />
              </form>
            </div>
          </div>

          <SelectUserModal
            selectedUser={selectedUser}
            onSave={(user) => {
              setSelectedUser(user);
              handleChange("userId", user.id);
              setIsSelectUserOpen(false);
            }}
            onCancel={() => setIsSelectUserOpen(false)}
          />
        </Popover>

        {/* Select Asset */}
        <Popover open={isSelectAssetOpen} onOpenChange={setIsSelectAssetOpen}>
          <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
            <AppLabel htmlFor="name" className="sm:pt-2" isRequired>
              Asset
            </AppLabel>
            <div className="grid gap-1">
              <form
                className="w-full sm:w-auto"
                onSubmit={(e) => {
                  e.preventDefault();
                  // onSearchSubmit();
                }}>
                <PopoverTrigger
                  render={
                    <ButtonGroup className="w-full sm:w-auto">
                      <Input
                        id="assetList"
                        value={selectedAsset?.assetName ?? ""}
                        readOnly
                        className="h-9 w-full border-border bg-background px-3 shadow-none focus-visible:ring-0 sm:w-auto"
                      />
                      <Button type="button" variant="outline" aria-label="Search">
                        <Search />
                      </Button>
                    </ButtonGroup>
                  }
                />
              </form>
            </div>
          </div>

          <SelectAssetModal
            selectedAsset={selectedAsset}
            onSave={(asset) => {
              setSelectedAsset(asset);
              handleChange("assetId", asset.id);
              setIsSelectAssetOpen(false);
            }}
            onCancel={() => setIsSelectAssetOpen(false)}
          />
        </Popover>

        {/* Installed Date */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="installedDate" className="sm:pt-2" isRequired>
            Assigned Date
          </AppLabel>
          <div className="grid gap-1">
            <DateFilter
              id="assignedDate"
              placeholder="dd/MM/yyyy"
              isDisablePast
              value={form.assignedDate}
              onChange={(date) => handleChange("assignedDate", date!)}
              className="w-full"
            />
            {errors.assignedDate && (
                <p className="text-xs text-destructive">{errors.assignedDate}</p>
            )}
          </div>
        </div>

        {/* Specification */}
        <div className="grid grid-cols-1 sm:grid-cols-[160px_1fr] items-start gap-1 sm:gap-4">
          <AppLabel htmlFor="specification" className="sm:pt-2" isRequired>
            Note
          </AppLabel>
          <div className="grid gap-1">
            <Textarea
              id="specification"
              value={form.note}
              onChange={(e) => handleChange("note", e.target.value)}
              rows={4}
              className="resize-none"
              maxLength={500}
            />
            {errors.note && (
              <p className="text-xs text-destructive">{errors.note}</p>
            )}
          </div>
        </div>

        {/* Actions */}
        <div className="flex justify-end gap-3 pt-2">
          <Button onClick={handleSubmit} disabled={isSaveDisabled}>
            Save
          </Button>
          <Button
            variant="outline"
            onClick={() => navigate("/assignments")}
            disabled={isPending}
          >
            Cancel
          </Button>
        </div>
      </div>
    </AppPage>
  );
}
