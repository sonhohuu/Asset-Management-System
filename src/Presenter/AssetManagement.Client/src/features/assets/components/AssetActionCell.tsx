import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Pencil, XCircle } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { AssetListItem } from "../types/asset.types";

export function AssetActionCell({ asset }: { asset: AssetListItem }) {
  const navigate = useNavigate();
  const [_deleteOpen, setDeleteOpen] = useState(false);

  return (
    <>
      <div className="flex items-center justify-end gap-2">
        <Button
          variant="ghost"
          size="icon-xs"
          onClick={(e) => {
            e.stopPropagation();
            navigate(`/assets/${asset.id}/edit`);
          }}
        >
          <Pencil className="size-4 fill-muted-foreground" />
        </Button>

        <Button
          variant="ghost"
          size="icon-xs"
          onClick={(e) => {
            e.stopPropagation();
            setDeleteOpen(true);
          }}
        >
          <XCircle className="size-4 text-destructive" />
        </Button>
      </div>
      {/* DeleteAssetDialog — implement in US-2405 */}
    </>
  );
}
