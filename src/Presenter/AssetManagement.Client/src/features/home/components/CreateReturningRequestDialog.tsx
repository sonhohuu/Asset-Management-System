import { useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";
import { AppDialog } from "@/shared/components/AppDialog";

import { useCreateReturningRequest } from "../hooks/useCreateReturningRequest";

type CreateReturningRequestDialogProps = {
  assignmentId: string;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
};

export function CreateReturningRequestDialog({
  assignmentId,
  open,
  onOpenChange,
  onSuccess,
}: Readonly<CreateReturningRequestDialogProps>) {
  const { mutate, isPending } = useCreateReturningRequest();
  const queryClient = useQueryClient();

  function handleSubmit() {
    mutate(assignmentId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["my-assignments"] });
        queryClient.invalidateQueries({ queryKey: ["assignments"] });
        queryClient.invalidateQueries({ queryKey: ["returning-requests"] });
        toast.success("Returning request created.");
        onSuccess();
      },
      onError: () => {
        toast.error("Failed to create returning request.");
      },
    });
  }

  return (
    <AppDialog
      open={open}
      onOpenChange={onOpenChange}
      title="Are you sure?"
      className="sm:max-w-md"
      testId="createReturningRequestDlg"
    >
      <div className="grid gap-6">
        <p className="text-zinc-600">
          Do you want to create a returning request for this asset?
        </p>

        <div className="flex gap-2">
          <Button
            data-testid="yesBtn"
            disabled={isPending}
            onClick={(event) => {
              event.stopPropagation();
              handleSubmit();
            }}
          >
            {isPending && <Spinner />}
            Yes
          </Button>

          <Button
            variant="outline"
            data-testid="noBtn"
            disabled={isPending}
            onClick={(event) => {
              event.stopPropagation();
              onOpenChange(false);
            }}
          >
            No
          </Button>
        </div>
      </div>
    </AppDialog>
  );
}
