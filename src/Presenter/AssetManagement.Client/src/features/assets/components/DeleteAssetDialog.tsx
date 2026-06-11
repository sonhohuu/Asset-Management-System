import { toast } from "sonner";
import { useState } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { Link } from "react-router-dom";

import { AppDialog } from "@/shared/components/AppDialog";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";

import { useDeleteAsset } from "../hooks/useDeleteAsset";
import type { AssetQueryState } from "../types/asset.types";

type DeleteAssetDialogProps = {
  assetId: string;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
  returnState?: AssetQueryState;
};

export function DeleteAssetDialog({
  assetId,
  open,
  onOpenChange,
  onSuccess,
  returnState,
}: DeleteAssetDialogProps) {
  const { mutate, isPending } = useDeleteAsset();
  const queryClient = useQueryClient();
  const [cannotDeleteOpen, setCannotDeleteOpen] = useState(false);

  function handleDelete() {
    mutate(assetId, {
      onSuccess: () => {
        queryClient.invalidateQueries({ queryKey: ["assets"] });
        toast.success("Asset deleted successfully");
        onSuccess();
      },
      onError: (error: any) => {
        const errorCode = error?.response?.data?.errorCode;
        if (errorCode === "BAD_REQUEST") {
          onOpenChange(false);
          setCannotDeleteOpen(true);
        } else {
          toast.error("Failed to delete asset");
        }
      },
    });
  }

  return (
    <>
      <AppDialog
        open={open}
        onOpenChange={onOpenChange}
        title="Are you sure?"
        className="sm:max-w-md"
      >
        <div className="grid gap-6">
          <p className="text-zinc-600">Do you want to delete this asset?</p>
          <div className="flex gap-2">
            <Button
              data-testid="delete-asset__confirm-dialog__delete-button"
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
              data-testid="delete-asset__confirm-dialog__cancel-button"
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

      <AppDialog
        open={cannotDeleteOpen}
        onOpenChange={setCannotDeleteOpen}
        title="Cannot Delete Asset"
        showCloseButton
        className="sm:max-w-md"
      >
        <p className="text-zinc-600">
          Cannot delete the asset because it belongs to one or more historical
          assignments.
          <br />
          If the asset is not able to be used anymore, please update its state
          in{" "}
          <Link
            data-testid="delete-asset__cannot-delete-dialog__edit-link"
            to={`/assets/${assetId}/edit`}
            state={{ returnState }}
            className="text-blue-500 underline"
          >
            Edit Asset page
          </Link>
        </p>
      </AppDialog>
    </>
  );
}
