import { useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";
import { AppDialog } from "@/shared/components/AppDialog";

import { useCancelReturningRequest } from "../hooks/useCancelReturningRequest";

type CancelReturningRequestDialogProps = {
  returningRequestId: string;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
};

export function CancelReturningRequestDialog({
  returningRequestId,
  open,
  onOpenChange,
  onSuccess,
}: Readonly<CancelReturningRequestDialogProps>) {
  const { mutate, isPending } = useCancelReturningRequest();
  const queryClient = useQueryClient();

  function handleSubmit() {
    mutate(returningRequestId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["returning-requests"] });
        toast.success("Returning request cancelled.");
        onSuccess();
      },
      onError: () => {
        toast.error("Failed to cancel returning request.");
      },
    });
  }

  return (
    <AppDialog
      open={open}
      onOpenChange={onOpenChange}
      title="Are you sure?"
      className="sm:max-w-md"
      testId="confirmDlg">
      <div className="grid gap-6">
        <p className="text-zinc-600">Do you want to cancel this returning request?</p>

        <div className="flex gap-2">
          <Button
            data-testid="yesBtn"
            disabled={isPending}
            onClick={(event) => {
              event.stopPropagation();
              handleSubmit();
            }}>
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
            }}>
            No
          </Button>
        </div>
      </div>
    </AppDialog>
  );
}
