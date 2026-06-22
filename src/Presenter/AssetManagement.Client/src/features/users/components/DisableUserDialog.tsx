import { toast } from "sonner";
import { useQueryClient } from "@tanstack/react-query";
import { useState } from "react";

import { AppDialog } from "@/shared/components/AppDialog";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";

import { useDeleteUser } from "../hooks/useDeleteUser";

type DisableUserDialogProps = {
  userId: string;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
};

export const ERROR_MESSAGES = {
  CANNOT_DISABLE_SELF: "User can't disable yourself",
  HAS_ACTIVE_ASSIGNMENTS: "Cannot disable user with valid assignments",
} as const;

export function DisableUserDialog({
  userId,
  open,
  onOpenChange,
  onSuccess,
}: DisableUserDialogProps) {
  const { mutate, isPending } = useDeleteUser();
  const queryClient = useQueryClient();
  const [cannotDisableDialogOpen, setCannotDisableDialogOpen] = useState(false);

  function handleDisable() {
    mutate(userId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["users"] });
        toast.success("User disabled successfully");
        onSuccess();
      },
      onError: (error: any) => {
        const errorCode = error?.response?.data?.errorCode;
        const message = error?.response?.data?.message;

        onOpenChange(false);

        if (errorCode === "BAD_REQUEST") {
          if (message === ERROR_MESSAGES.CANNOT_DISABLE_SELF) {
            toast.error(message);
          } else if (message === ERROR_MESSAGES.HAS_ACTIVE_ASSIGNMENTS) {
            setCannotDisableDialogOpen(true);
          }
        } else {
          toast.error("Failed to disable user");
        }
      },
    });
  }

  return (
    <>
      <AppDialog
        open={open}
        onOpenChange={onOpenChange}
        title="Are you sure?"
        className="sm:max-w-md"
      >
        <div className="grid gap-6">
          <p className="text-zinc-600">Do you want to disable this user?</p>
          <div className="flex gap-2">
            <Button
              data-testid="disable-user__confirm-dialog__disable-button"
              disabled={isPending}
              onClick={(event) => {
                event.stopPropagation();
                handleDisable();
              }}
            >
              {isPending && <Spinner />}
              Disable
            </Button>
            <Button
              data-testid="disable-user__confirm-dialog__cancel-button"
              variant="outline"
              disabled={isPending}
              onClick={(event) => {
                event.stopPropagation();
                onOpenChange(false);
              }}
            >
              Cancel
            </Button>
          </div>
        </div>
      </AppDialog>

      <AppDialog
        open={cannotDisableDialogOpen}
        onOpenChange={setCannotDisableDialogOpen}
        title="Can not disable user"
        showCloseButton
        className="sm:max-w-md"
      >
        <p className="text-zinc-600">
          There are valid assignments belonging to this user.
          <br />
          Please close all assignments before disabling user.
        </p>
      </AppDialog>
    </>
  );
}
