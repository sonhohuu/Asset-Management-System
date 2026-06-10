import { Check, X, RotateCcw } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { MyAssignmentListItem } from "../types/myAssignment.types";

type Props = { assignment: MyAssignmentListItem };

export function MyAssignmentActionCell({ assignment }: Readonly<Props>) {
  const isWFA = assignment.state === 0;
  const isAccepted = assignment.state === 1;

  return (
    <div className="flex items-center gap-1" onClick={(e) => e.stopPropagation()}>
      <Button
        size="icon"
        variant="ghost"
        disabled={!isWFA}
        className="text-green-600 disabled:opacity-30"
        onClick={() => { /* stub */ }}
      >
        <Check className="size-4" />
      </Button>
      <Button
        size="icon"
        variant="ghost"
        disabled={!isWFA}
        className="text-destructive disabled:opacity-30"
        onClick={() => { /* stub */ }}
      >
        <X className="size-4" />
      </Button>
      <Button
        size="icon"
        variant="ghost"
        disabled={!isAccepted}
        className="text-blue-500 disabled:opacity-30"
        onClick={() => { /* stub */ }}
      >
        <RotateCcw className="size-4" />
      </Button>
    </div>
  );
}
