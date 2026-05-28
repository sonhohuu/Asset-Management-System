import { toast } from "sonner";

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

import { useDeleteUser } from "./hooks/useDeleteUser";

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
  const { mutate, isLoading } = useDeleteUser();

  async function handleDisable() {
    try {
      await mutate(userId);
      toast.success("User disabled successfully");
      onSuccess();
    } catch {
      toast.error("Failed to disable user");
    }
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
            disabled={isLoading}
            onClick={(event) => {
              event.preventDefault();
              handleDisable();
            }}
          >
            {isLoading ? "Disabling..." : "Disable"}
          </AlertDialogAction>

          <AlertDialogCancel disabled={isLoading}>Cancel</AlertDialogCancel>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
