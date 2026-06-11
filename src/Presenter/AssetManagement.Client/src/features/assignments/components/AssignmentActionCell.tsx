import { useNavigate } from "react-router-dom";

import { Pencil, RotateCcw, XCircle } from "lucide-react";

import { Button } from "@/components/ui/button";

import type { AssignmentListItem } from "../types/assignment.types";

interface AssignmentActionCellProps {
  assignment: AssignmentListItem;
}

export function AssignmentActionCell({ assignment }: AssignmentActionCellProps) {
  const isWaiting = assignment.state === "WaitingForAcceptance";
  const isAccepted = assignment.state === "Accepted";

  const navigate = useNavigate();

  return (
    <div
      className="flex items-center justify-end gap-2"
      onClick={(e) => e.stopPropagation()}
      style={{ cursor: "default" }}>
      <span className={!isWaiting ? "cursor-default" : undefined}>
        <Button
          variant="ghost"
          size="icon-xs"
          disabled={!isWaiting}
          onClick={(e) => {
            e.stopPropagation();
            navigate(`/assignments/${assignment.id}/edit`);
          }}>
          <Pencil className="size-4 fill-muted-foreground" />
        </Button>
      </span>

      <span className={!isWaiting ? "cursor-default" : undefined}>
        <Button
          variant="ghost"
          size="icon-xs"
          disabled={!isWaiting}
          onClick={(e) => {
            e.stopPropagation();
          }}>
          <XCircle className="size-4 text-destructive" />
        </Button>
      </span>

      <span className={!isAccepted ? "cursor-default" : undefined}>
        <Button
          variant="ghost"
          size="icon-xs"
          disabled={!isAccepted}
          onClick={(e) => {
            e.stopPropagation();
          }}>
          <RotateCcw className="size-4 text-blue-500" />
        </Button>
      </span>
    </div>
  );
}
