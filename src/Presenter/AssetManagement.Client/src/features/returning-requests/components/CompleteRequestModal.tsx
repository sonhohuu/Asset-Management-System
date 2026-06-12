import { useQueryClient } from "@tanstack/react-query";
import { useCompleteReturningRequest } from "../hooks/useCompleteReturningRequest";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import { AppDialog } from "@/shared/components/AppDialog";
import { Spinner } from "@/components/ui/spinner";

type CompleteReturningRequestDialogProps = {
    requestId: string;
    open: boolean;
    onOpenChange: (open: boolean) => void;
    onSuccess: () => void;
}
export function CompleteReturningRequestDialog({
    requestId,
    open,
    onOpenChange,
    onSuccess
}: CompleteReturningRequestDialogProps) {
    const { mutate, isPending } = useCompleteReturningRequest();
    const queryClient = useQueryClient();

    function handleComplete() {
        mutate(requestId, {
            onSuccess: () => {
                queryClient.invalidateQueries({ queryKey: ["returning-requests"] });
                toast.success("Request completed successfully!");
                onSuccess();
            },
            onError: (error: any) => {
                const errorCode = error?.response?.data?.errorCode;
                const errorMessage = error?.response?.data?.message;
                if (errorCode == "BAD_REQUEST") {
                    onOpenChange(false);
                    toast.error(errorMessage);
                }
            }
        })
    }

    return (
        <>
            <AppDialog
                open={open}
                onOpenChange={onOpenChange}
                title="Are you sure?"
                titleTestId="modalTitle"
                testId="completeRequestModal"
                className="sm:max-w-md"
            >
                <div className="grid gap-6">
                    <p className="text-zinc-600">Do you want to mark this returning request as 'Completed'?</p>
                    <div className="flex gap-2">
                        <Button
                            data-testid="complete-request__confirm-dialog__yes-button"
                            disabled={isPending}
                            onClick={(event) => {
                                event.stopPropagation();
                                handleComplete();
                            }}
                        >
                            {isPending && <Spinner />}
                            Yes
                        </Button>
                        <Button
                            data-testid="complete-request__confirm-dialog__no-button"
                            variant="outline"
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
        </>
    )
}