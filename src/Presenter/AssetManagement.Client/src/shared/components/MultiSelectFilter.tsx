import { Funnel } from "lucide-react";

import { Button } from "@/components/ui/button";
import {
  DropdownMenu,
  DropdownMenuCheckboxItem,
  DropdownMenuContent,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { cn } from "@/lib/utils";

type MultiSelectFilterProps = {
  label: string;
  options: string[];
  selectedValues: string[];
  onChange: (values: string[]) => void;
  width?: number | string;
  className?: string;
  testId?: string;
};

export function MultiSelectFilter({
  label,
  options,
  selectedValues,
  onChange,
  width,
  className,
  testId,
}: Readonly<MultiSelectFilterProps>) {
  const isAllSelected = selectedValues.length === options.length;

  function toggleValue(value: string) {
    if (selectedValues.includes(value)) {
      onChange(selectedValues.filter((item) => item !== value));
    } else {
      onChange([...selectedValues, value]);
    }
  }

  function toggleAll() {
    onChange(isAllSelected ? [] : options);
  }

  const checkboxItemClassName = cn(
    "cursor-pointer rounded-none px-0 py-1.5 pr-0 pl-0 text-sm",
    "focus:bg-transparent focus:text-foreground",
  );

  const indicatorClassName = cn(
    "static order-first size-5 rounded-md border border-border bg-background text-primary",
    "[&_svg]:size-5 [&_svg]:stroke-[3]",
  );

  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        render={
          <Button
            variant="outline"
            data-testid={testId}
            className={cn(
              "h-9 w-48 justify-between border-border bg-background p-0 font-normal shadow-none",
              className,
              `w-${width}`,
            )}
          />
        }
      >
        <span className="px-3 text-sm text-muted-foreground">{label}</span>

        <span className="flex h-full w-10 items-center justify-center border-l border-border">
          <Funnel className="size-4 fill-foreground text-foreground" />
        </span>
      </DropdownMenuTrigger>

      <DropdownMenuContent
        align="start"
        sideOffset={0}
        className={cn(
          "max-h-88 w-48 overflow-y-auto rounded-t-none border border-border p-2 shadow-none bg-[#f5f5f5]",
          `w-${width}`,
        )}
      >
        <DropdownMenuCheckboxItem
          checked={isAllSelected}
          onCheckedChange={toggleAll}
          className={checkboxItemClassName}
          indicatorClassName={indicatorClassName}
        >
          All
        </DropdownMenuCheckboxItem>

        {options.map((option) => (
          <DropdownMenuCheckboxItem
            key={option}
            checked={selectedValues.includes(option)}
            onCheckedChange={() => toggleValue(option)}
            className={checkboxItemClassName}
            indicatorClassName={indicatorClassName}
          >
            <span className="whitespace-nowrap">{option}</span>
          </DropdownMenuCheckboxItem>
        ))}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
