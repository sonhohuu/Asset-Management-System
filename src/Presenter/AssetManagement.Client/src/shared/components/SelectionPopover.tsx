import type { ReactNode } from "react";

import { Button } from "@/components/ui/button";
import { PopoverContent } from "@/components/ui/popover";
import { cn } from "@/lib/utils";

type SelectionPopoverProps = {
  children: ReactNode;
  footerContent?: ReactNode;
  onSave: () => void;
  onCancel: () => void;
  saveDisabled?: boolean;
  className?: string;
  bodyClassName?: string;
};

export function SelectionPopover({
  children,
  footerContent,
  onSave,
  onCancel,
  saveDisabled = false,
  className,
  bodyClassName,
}: Readonly<SelectionPopoverProps>) {
  return (
    <PopoverContent
      align="start"
      side="bottom"
      sideOffset={8}
      className={cn(
        "w-[760px] rounded-xl border border-zinc-300 bg-white p-0 shadow-md",
        className,
      )}>
      <div className={cn("px-6 py-4", bodyClassName)}>
        {children}
      </div>

      <div className="flex items-end justify-between gap-4 px-6">
        <div className="min-w-0 flex-1">{footerContent}</div>
      </div>
      <div className="flex justify-end shrink-0 gap-3 mb-2 px-6">
        <Button type="button" onClick={onSave} disabled={saveDisabled}>
          Save
        </Button>

        <Button type="button" variant="outline" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </PopoverContent>
  );
}
