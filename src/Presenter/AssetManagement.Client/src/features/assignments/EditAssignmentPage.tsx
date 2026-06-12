import { useEffect, useRef, useState } from "react";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { toast } from "sonner";
import { Search } from "lucide-react";

import { Button } from "@/components/ui/button";
import { ButtonGroup } from "@/components/ui/button-group";
import { Input } from "@/components/ui/input";
import { Popover, PopoverTrigger } from "@/components/ui/popover";
import { Spinner } from "@/components/ui/spinner";
import { Textarea } from "@/components/ui/textarea";
import type { AssetListItem } from "@/features/assets/types/asset.types";
import { AppLabel } from "@/shared/components/AppLabel";
import { AppPage } from "@/shared/components/AppPage";
import { DateFilter } from "@/shared/components/DateFilter";

import { userApi } from "../users/api/user.api";
import type { UserRow } from "../users/types/user.types";
import { SelectAssetModal } from "./components/SelectAssetModal";
import { SelectUserModal } from "./components/SelectUserModal";
import { useEditAssignment } from "./hooks/useEditAssignment";
import { useGetAssignmentWithFullName } from "./hooks/useGetAssignmentWithFullName";
import { type EditAssignmentFormValues, editAssignmentSchema } from "./schemas/assignment.schema";
import type { AssignmentQueryState } from "./types/assignment.types";
import { parseAssignmentUtcDate } from "./utils/assignmentDate";

type EditAssignmentFormErrors = Partial<Record<keyof EditAssignmentFormValues, string>>;
const DEFAULT_USER_MODAL_PAGE_SIZE = 5;

export function EditAssignmentPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const returnState = (location.state as { returnState?: AssignmentQueryState } | null)
    ?.returnState;

  const {
    data: assignment,
    isPending: isLoading,
    isError,
    error,
  } = useGetAssignmentWithFullName(id!);
  const { mutate: editAssignment, isPending: isSaving, isSuccess } = useEditAssignment();

  const [isSelectUserOpen, setIsSelectUserOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserRow | null>(null);
  const [isSelectAssetOpen, setIsSelectAssetOpen] = useState(false);
  const [selectedAsset, setSelectedAsset] = useState<AssetListItem | null>(null);
  const [form, setForm] = useState<EditAssignmentFormValues>({
    userId: "",
    assetId: "",
    assignedDate: new Date(),
    note: "",
  });
  const [errors, setErrors] = useState<EditAssignmentFormErrors>({});
  const [currentUserModalPage, setCurrentUserModalPage] = useState(1);
  const [userModalPageSize, setUserModalPageSize] = useState(DEFAULT_USER_MODAL_PAGE_SIZE);
  const [isResolvingUserModalPage, setIsResolvingUserModalPage] = useState(false);
  const userModalRequestIdRef = useRef(0);

  useEffect(() => {
    if (!assignment) return;

    setSelectedUser({
      id: assignment.assignedToUserId,
      staffCode: assignment.assignedToStaffCode,
      fullName: assignment.assignedToFullName,
      username: assignment.assignedToUsername,
      joinedDate: "",
      type: "Staff",
      isDisabled: false,
      hasValidAssignments: false,
    });

    setForm((prev) => ({
      ...prev,
      userId: assignment.assignedToUserId,
      assetId: assignment.assetId,
      assignedDate: parseAssignmentUtcDate(assignment.assignedDate),
      note: assignment.note ?? "",
    }));
  }, [assignment]);

  useEffect(() => {
    if (!isSelectUserOpen || !selectedUser) return;

    const selectedUserId = selectedUser.id;
    const requestId = userModalRequestIdRef.current + 1;
    userModalRequestIdRef.current = requestId;

    async function resolveCurrentUserPage() {
      try {
        const pageLookup = await userApi.getUserPage(selectedUserId, {
          sortBy: "fullName",
          sortDir: "asc",
          pageSize: userModalPageSize,
        });

        if (userModalRequestIdRef.current === requestId) {
          setCurrentUserModalPage(pageLookup.page);
        }
      } catch {
        if (userModalRequestIdRef.current === requestId) {
          setCurrentUserModalPage(1);
        }
      }
    }

    void resolveCurrentUserPage();
  }, [isSelectUserOpen, selectedUser, userModalPageSize]);

  async function handleUserModalOpenChange(nextOpen: boolean) {
    if (!nextOpen) {
      userModalRequestIdRef.current += 1;
      setIsResolvingUserModalPage(false);
      setIsSelectUserOpen(false);
      return;
    }

    const requestId = userModalRequestIdRef.current + 1;
    userModalRequestIdRef.current = requestId;

    if (!selectedUser) {
      setCurrentUserModalPage(1);
      setIsSelectUserOpen(true);
      return;
    }

    setIsResolvingUserModalPage(true);

    try {
      const pageLookup = await userApi.getUserPage(selectedUser.id, {
        sortBy: "fullName",
        sortDir: "asc",
        pageSize: userModalPageSize,
      });

      if (userModalRequestIdRef.current === requestId) {
        setCurrentUserModalPage(pageLookup.page);
      }
    } catch {
      if (userModalRequestIdRef.current === requestId) {
        setCurrentUserModalPage(1);
      }
    } finally {
      if (userModalRequestIdRef.current === requestId) {
        setIsResolvingUserModalPage(false);
        setIsSelectUserOpen(true);
      }
    }
  }

  const isFormComplete =
    form.userId !== "" &&
    form.assetId !== "" &&
    form.assignedDate !== undefined &&
    form.note.trim() !== "";

  const isSaveDisabled =
    !isFormComplete || isSaving || isSuccess || Object.values(errors).some(Boolean);

  function handleChange<K extends keyof EditAssignmentFormValues>(
    field: K,
    value: EditAssignmentFormValues[K],
  ) {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => ({ ...prev, [field]: undefined }));
  }

  function validate(): boolean {
    const result = editAssignmentSchema.safeParse(form);
    if (!result.success) {
      const next: EditAssignmentFormErrors = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof EditAssignmentFormValues;
        if (!next[field]) next[field] = issue.message;
      }
      setErrors(next);
      return false;
    }

    setErrors({});
    return true;
  }

  function handleSubmit() {
    if (!id) return;
    if (!validate()) return;

    editAssignment(
      { id, values: form },
      {
        onSuccess: () => {
          toast.success("Assignment updated successfully.");
          navigate("/assignments", {
            state: {
              returnState: {
                ...(returnState ?? {}),
                sortBy: "assignedDate",
                sortDir: "desc",
                page: 1,
              },
            },
          });
        },
        onError: (submitError) => {
          toast.error(submitError.message || "Failed to update assignment.");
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

  if (isError) {
    return (
      <AppPage title="Edit Assignment" className="px-10 py-12 max-w-2xl">
        <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
          <p className="font-medium text-destructive">Failed to load assignment.</p>
          <p className="mt-1 text-sm text-muted-foreground">
            {error instanceof Error ? error.message : "Unexpected error occurred."}
          </p>
        </div>
      </AppPage>
    );
  }

  return (
    <AppPage title="Edit Assignment" className="px-10 py-12 max-w-2xl">
      <h2 className="mb-6 text-xl font-semibold text-primary">Edit Assignment</h2>

      <div className="grid gap-5">
        <Popover open={isSelectUserOpen} onOpenChange={handleUserModalOpenChange}>
          <div className="grid grid-cols-1 items-start gap-1 sm:grid-cols-[160px_1fr] sm:gap-4">
            <AppLabel htmlFor="user" className="sm:pt-2" isRequired>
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
                        id="user"
                        placeholder="Search..."
                        value={selectedUser?.fullName ?? assignment?.assignedToFullName ?? ""}
                        readOnly
                        className="h-9 w-full border-border bg-background px-3 shadow-none focus-visible:ring-0 sm:w-auto"
                      />
                      <Button
                        type="button"
                        variant="outline"
                        aria-label="Search"
                        disabled={isResolvingUserModalPage}>
                        {isResolvingUserModalPage ? <Spinner /> : <Search />}
                      </Button>
                    </ButtonGroup>
                  }
                />
              </form>
              {errors.userId && <p className="text-xs text-destructive">{errors.userId}</p>}
            </div>
          </div>

          <SelectUserModal
            open={isSelectUserOpen}
            initialPage={currentUserModalPage}
            initialPageSize={userModalPageSize}
            selectedUser={selectedUser}
            onPageSizeChange={setUserModalPageSize}
            onSave={(user) => {
              setSelectedUser(user);
              handleChange("userId", user.id);
              setIsSelectUserOpen(false);
            }}
            onCancel={() => setIsSelectUserOpen(false)}
          />
        </Popover>

        <Popover open={isSelectAssetOpen} onOpenChange={setIsSelectAssetOpen}>
          <div className="grid grid-cols-1 items-start gap-1 sm:grid-cols-[160px_1fr] sm:gap-4">
            <AppLabel htmlFor="asset" className="sm:pt-2" isRequired>
              Asset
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
                        id="asset"
                        placeholder="Search..."
                        value={selectedAsset?.assetName ?? assignment?.assetName ?? ""}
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
              {errors.assetId && <p className="text-xs text-destructive">{errors.assetId}</p>}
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

        <div className="grid grid-cols-1 items-start gap-1 sm:grid-cols-[160px_1fr] sm:gap-4">
          <AppLabel htmlFor="assignedDate" className="sm:pt-2" isRequired>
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

        <div className="grid grid-cols-1 items-start gap-1 sm:grid-cols-[160px_1fr] sm:gap-4">
          <AppLabel htmlFor="note" className="sm:pt-2" isRequired>
            Note
          </AppLabel>
          <div className="grid gap-1">
            <Textarea
              id="note"
              value={form.note}
              onChange={(e) => handleChange("note", e.target.value)}
              rows={4}
              className="resize-none"
              maxLength={500}
            />
            {errors.note && <p className="text-xs text-destructive">{errors.note}</p>}
          </div>
        </div>

        <div className="flex justify-end gap-3 pt-2">
          <Button data-testid="saveBtn" onClick={handleSubmit} disabled={isSaveDisabled}>
            {isSaving && <Spinner />}
            Save
          </Button>
          <Button
            variant="outline"
            data-testid="cancelBtn"
            onClick={() => navigate("/assignments", { state: { returnState } })}
            disabled={isSaving}>
            Cancel
          </Button>
        </div>
      </div>
    </AppPage>
  );
}
