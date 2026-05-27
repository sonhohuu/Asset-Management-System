import { useState } from "react";
import { toast } from "sonner";
import { XCircle } from "lucide-react";

import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Button } from "@/components/ui/button";

import { useDeleteUser } from "./hooks/useDeleteUser";

type DisableUserDialogProps = {
  userId: string;
  disabled?: boolean;
  onSuccess: () => void;
};

export function DisableUserDialog({ userId, disabled, onSuccess }: DisableUserDialogProps) {
  const [open, setOpen] = useState(false);
  const { mutate, isLoading } = useDeleteUser();

  async function handleDisable() {
    try {
      await mutate(userId);
      toast.success("User disabled successfully");
      setOpen(false);
      onSuccess();
    } catch {
      toast.error("Failed to disable user");
    }
  }

  return (
    <AlertDialog open={open} onOpenChange={setOpen}>
      <AlertDialogTrigger render={
        <Button
          variant="ghost"
          size="icon-xs"
          disabled={disabled}
          onClick={(e) => e.stopPropagation()}
        />
      }>
        <XCircle className="size-4 text-destructive" />
      </AlertDialogTrigger>

      <AlertDialogContent>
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
            onClick={(e) => {
              e.preventDefault();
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