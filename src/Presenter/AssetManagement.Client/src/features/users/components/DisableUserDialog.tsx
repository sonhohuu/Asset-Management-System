import { toast } from "sonner";
import { useQueryClient } from '@tanstack/react-query';

import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";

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
        queryClient.invalidateQueries({ queryKey: ['users'] });
        toast.success("User disabled successfully");
        onSuccess();
      },
      onError: () => {
        toast.error("Failed to disable user");
      },
    });
  }

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent
        onClick={(event) => {
          event.stopPropagation();
        }}
      >
        <AlertDialogHeader>
          <AlertDialogTitle className="text-destructive">
            Are you sure?
          </AlertDialogTitle>

          <AlertDialogDescription>
            Do you want to disable this user?
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogAction
            className="bg-destructive text-white hover:bg-destructive/90"
            disabled={isPending}
            onClick={(event) => {
              event.preventDefault();
              handleDisable();
            }}
          >
            {isPending ? "Disabling..." : "Disable"}
          </AlertDialogAction>

          <AlertDialogCancel disabled={isPending}>Cancel</AlertDialogCancel>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
