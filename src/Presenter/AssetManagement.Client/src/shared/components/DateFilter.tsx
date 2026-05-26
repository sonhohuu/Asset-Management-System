import { format } from "date-fns";
import { CalendarIcon } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Calendar } from "@/components/ui/calendar";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "@/components/ui/popover";
import { cn } from "@/lib/utils";

type DateFilterProps = {
  label: string;
  value?: Date;
  onChange: (date: Date | undefined) => void;
  className?: string;
};

export function DateFilter({
  label,
  value,
  onChange,
  className,
}: Readonly<DateFilterProps>) {
  return (
    <Popover>
      <PopoverTrigger
        render={
          <Button
            variant="outline"
            className={cn(
              "h-9 w-52 justify-between border-border bg-background p-0 font-normal shadow-none",
              className,
            )}
          />
        }
      >
        <span
          className={cn(
            "px-3 text-sm",
            value ? "text-foreground" : "text-muted-foreground",
          )}
        >
          {value ? format(value, "dd/MM/yyyy") : label}
        </span>

        <span className="flex h-full w-10 items-center justify-center border-l border-border">
          <CalendarIcon className="size-4 text-foreground stroke-3" />
        </span>
      </PopoverTrigger>

      <PopoverContent
        align="start"
        sideOffset={0}
        className="w-auto rounded-t-none border-border p-0 shadow-none"
      >
        <Calendar
          mode="single"
          selected={value}
          onSelect={onChange}
          // initialFocus
        />
      </PopoverContent>
    </Popover>
  );
}
