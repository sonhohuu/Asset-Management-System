import { toast } from "sonner";
import { useQueryClient } from "@tanstack/react-query";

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

export function DisableUserDialog({
  userId,
  open,
  onOpenChange,
  onSuccess,
}: DisableUserDialogProps) {
  const { mutate, isPending } = useDeleteUser();
  const queryClient = useQueryClient();

  function handleDisable() {
    mutate(userId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["users"] });
        toast.success("User disabled successfully");
        onSuccess();
      },
      onError: () => {
        toast.error("Failed to disable user");
      },
    });
  }

  return (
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
  );
}
