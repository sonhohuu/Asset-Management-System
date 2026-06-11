import { toast } from "sonner";
import { useQueryClient } from "@tanstack/react-query";

import { AppDialog } from "@/shared/components/AppDialog";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";
import { useRespondAssignment } from "../hooks/useRespondAssignment";

type Action = "Accept" | "Decline";

type RespondAssignmentDialogProps = {
  assignmentId: string;
  action: Action;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
};

export function RespondAssignmentDialog({
  assignmentId,
  action,
  open,
  onOpenChange,
  onSuccess,
}: Readonly<RespondAssignmentDialogProps>) {
  const { mutate, isPending } = useRespondAssignment();
  const queryClient = useQueryClient();

  function handleSubmit() {
    mutate(
      { id: assignmentId, action },
      {
        onSuccess: () => {
          queryClient.invalidateQueries({ queryKey: ["my-assignments"] });
          toast.success(
            action === "Accept"
              ? "Assignment accepted."
              : "Assignment declined.",
          );
          onSuccess();
        },
        onError: () => {
          toast.error("Failed to respond to assignment.");
        },
      },
    );
  }

  const bodyText =
    action === "Accept"
      ? "Do you want to accept this assignment?"
      : "Do you want to decline this assignment?";

  return (
    <div data-testid="confirmDlg">
      <AppDialog
        open={open}
        onOpenChange={onOpenChange}
        title="Are you sure?"
        className="sm:max-w-md"
      >
        <div className="grid gap-6">
          <p className="text-zinc-600">{bodyText}</p>

          <div className="flex gap-2">
            <Button
              data-testid="submitBtn"
              disabled={isPending}
              onClick={(e) => {
                e.stopPropagation();
                handleSubmit();
              }}
            >
              {isPending && <Spinner />}
              {action}
            </Button>

            <Button
              variant="outline"
              data-testid="cancelBtn"
              disabled={isPending}
              onClick={(e) => {
                e.stopPropagation();
                onOpenChange(false);
              }}
            >
              Cancel
            </Button>
          </div>
        </div>
      </AppDialog>
    </div>
  );
}
