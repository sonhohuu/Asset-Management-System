import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Pencil, XCircle } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { AssetListItem, AssetQueryState } from "../types/asset.types";
import { DeleteAssetDialog } from "./DeleteAssetDialog";

interface AssetActionCellProps {
  asset: AssetListItem;
  returnState?: AssetQueryState;
}

export function AssetActionCell({ asset, returnState }: AssetActionCellProps) {
  const navigate = useNavigate();
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);

  const isRecycled = asset.state === "Recycled";
  const isAssigned = asset.state === "Assigned";

  return (
    <>
      <div
        className="flex items-center justify-end gap-2"
        onClick={(e) => e.stopPropagation()}
        style={{ cursor: "default" }}
      >
        <span
          className={isRecycled || isAssigned ? "cursor-default" : undefined}
        >
          <Button
            variant="ghost"
            size="icon-xs"
            data-testid="manage-asset__table__edit-button"
            disabled={isRecycled || isAssigned}
            onClick={(e) => {
              e.stopPropagation();
              navigate(`/assets/${asset.id}/edit`, { state: { returnState } });
            }}
          >
            <Pencil className="size-4 fill-muted-foreground" />
          </Button>
        </span>

        <span
          className={isRecycled || isAssigned ? "cursor-default" : undefined}
        >
          <Button
            variant="ghost"
            size="icon-xs"
            data-testid="manage-asset__table__delete-button"
            disabled={isRecycled || isAssigned}
            onClick={(e) => {
              e.stopPropagation();
              setDeleteDialogOpen(true);
            }}
          >
            <XCircle className="size-4 text-destructive" />
          </Button>
        </span>
      </div>
      {/* DeleteAssetDialog — implement in US-2405 */}
      <DeleteAssetDialog
        assetId={asset.id}
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        onSuccess={() => {
          setDeleteDialogOpen(false);
        }}
        returnState={returnState}
      />
    </>
  );
}
