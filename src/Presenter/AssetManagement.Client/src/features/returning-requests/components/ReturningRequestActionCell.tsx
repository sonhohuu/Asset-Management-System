import { Check, X } from "lucide-react";

import { Button } from "@/components/ui/button";

import type { ReturningRequestListItem } from "../types/returningRequest.types";

type ReturningRequestActionCellProps = {
  request: ReturningRequestListItem;
};

export function ReturningRequestActionCell({
  request,
}: Readonly<ReturningRequestActionCellProps>) {
  const canAct = request.state === "WaitingForReturning";

  return (
    <div className="flex items-center justify-end gap-1">
      <Button
        type="button"
        variant="ghost"
        size="icon-xs"
        disabled={!canAct}
        aria-label="Complete returning request"
      >
        <Check className="size-5 stroke-[3] text-destructive" />
      </Button>
      <Button
        type="button"
        variant="ghost"
        size="icon-xs"
        disabled={!canAct}
        aria-label="Cancel returning request"
      >
        <X className="size-5 stroke-[3] text-foreground" />
      </Button>
    </div>
  );
}
