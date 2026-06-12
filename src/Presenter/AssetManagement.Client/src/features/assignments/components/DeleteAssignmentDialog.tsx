import { useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";
import { AppDialog } from "@/shared/components/AppDialog";

import { useDeleteAssignment } from "../hooks/useDeleteAssignment";

type DeleteAssignmentDialogProps = {
  assignmentId: string;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
};

export function DeleteAssignmentDialog({
  assignmentId,
  open,
  onOpenChange,
  onSuccess,
}: DeleteAssignmentDialogProps) {
  const { mutate, isPending } = useDeleteAssignment();
  const queryClient = useQueryClient();

  function handleDelete() {
    mutate(assignmentId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["assignments"] });
        toast.success("Assignment deleted successfully");
        onSuccess();
      },
      onError: () => {
        toast.error("Failed to delete assignment");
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
        <p className="text-zinc-600">
          Do you want to delete this assignment?
        </p>

        <div className="flex gap-2">
          <Button
            data-testid="deleteBtn"
            disabled={isPending}
            onClick={(event) => {
              event.stopPropagation();
              handleDelete();
            }}
          >
            {isPending && <Spinner />}
            Delete
          </Button>

          <Button
            data-testid="cancelBtn"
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
