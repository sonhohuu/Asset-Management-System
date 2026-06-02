import { toast } from "sonner";
import { useQueryClient } from "@tanstack/react-query";

import { AppDialog } from "@/shared/components/AppDialog";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";

import { useDeleteAsset } from "../hooks/useDeleteAsset";

type DeleteAssetDialogProps = {
  assetId: string;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
};

export function DeleteAssetDialog({
  assetId,
  open,
  onOpenChange,
  onSuccess,
}: DeleteAssetDialogProps) {
  const { mutate, isPending } = useDeleteAsset();
  const queryClient = useQueryClient();

  function handleDelete() {
    mutate(assetId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["assets"] });
        toast.success("Asset deleted successfully");
        onSuccess();
      },
      onError: () => {
        toast.error("Failed to delete asset");
      },
    });
  }

  return (
    <AppDialog
      open={open}
      onOpenChange={onOpenChange}
      title="Are you sure?"
      className="sm:max-w-md">
      <div className="grid gap-6">
        <p className="text-zinc-600">Do you want to delete this asset?</p>

        <div className="flex gap-2">
          <Button
            disabled={isPending}
            onClick={(event) => {
              event.stopPropagation();
              handleDelete();
            }}>
            {isPending && <Spinner />}
            Delete
          </Button>

          <Button
            variant="outline"
            disabled={isPending}
            onClick={(event) => {
              event.stopPropagation();
              onOpenChange(false);
            }}>
            Cancel
          </Button>
        </div>
      </div>
    </AppDialog>
  );
}
