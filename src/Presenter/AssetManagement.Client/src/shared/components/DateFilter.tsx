import { CalendarIcon } from "lucide-react";
import { useEffect, useState } from "react";
import { format, getDaysInMonth, isValid, parse, startOfDay } from "date-fns";

import { Button } from "@/components/ui/button";
import { ButtonGroup } from "@/components/ui/button-group";
import { Calendar } from "@/components/ui/calendar";
import { Input } from "@/components/ui/input";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "@/components/ui/popover";
import { cn } from "@/lib/utils";

type DateFilterProps = {
  value?: Date;
  onChange: (date: Date | undefined) => void;
  className?: string;
  placeholder?: string;
  isDisablePast?: boolean;
  isDisableFuture?: boolean;
} & Omit<React.InputHTMLAttributes<HTMLInputElement>, "value" | "onChange">;

const MAX_DAY_BY_MONTH = [31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

function clampDay(day: number, month?: number, year?: number): number {
  if (day < 1) return 1;
  if (month && month >= 1 && month <= 12) {
    if (year && year >= 1000) {
      return Math.min(day, getDaysInMonth(new Date(year, month - 1)));
    }
    return Math.min(day, MAX_DAY_BY_MONTH[month - 1]);
  }
  return Math.min(day, 31);
}

function clampMonth(month: number): number {
  return Math.min(Math.max(month, 1), 12);
}

export function DateFilter({
  value,
  onChange,
  className,
  placeholder = "dd/MM/yyyy",
  isDisablePast = false,
  isDisableFuture = false,
  ...inputProps
}: Readonly<DateFilterProps>) {
  const [inputValue, setInputValue] = useState(
    value ? format(value, "dd/MM/yyyy") : "",
  );
  const [open, setOpen] = useState(false);

  function isBlockedDate(date: Date) {
    const normalizedDate = startOfDay(date).getTime();
    const today = startOfDay(new Date()).getTime();

    if (isDisablePast && normalizedDate < today) {
      return true;
    }

    if (isDisableFuture && normalizedDate > today) {
      return true;
    }

    return false;
  }

  useEffect(() => {
    if (value && isValid(value)) {
      const formatted = format(value, "dd/MM/yyyy");
      setInputValue((prev) => (prev !== formatted ? formatted : prev));
    }
  }, [value]);

  function handleInputChange(e: React.ChangeEvent<HTMLInputElement>) {
    const isAdding = e.target.value.length > inputValue.length;

    let raw = e.target.value.replace(/[^\d/]/g, "");

    if (!isAdding) {
      setInputValue(raw);
      if (raw === "") {
        onChange(undefined);
      } else if (raw.length === 10) {
        const isFullFormat = /^\d{2}\/\d{2}\/\d{4}$/.test(raw);
        if (isFullFormat) {
          const parsed = parse(raw, "dd/MM/yyyy", new Date());
          onChange(
            isValid(parsed) && !isBlockedDate(parsed) ? parsed : undefined,
          );
        } else {
          onChange(undefined);
        }
      } else {
        onChange(undefined);
      }
      return;
    }

    const parts = raw.split("/");
    const ddRaw = parts[0] ?? "";
    const mmRaw = parts[1];
    const yyyyRaw = parts[2];

    let ddResult = ddRaw;

    if (ddRaw.length === 2) {
      const day = parseInt(ddRaw, 10);
      const month = mmRaw !== undefined ? parseInt(mmRaw, 10) : undefined;
      const year =
        yyyyRaw && yyyyRaw.length === 4 ? parseInt(yyyyRaw, 10) : undefined;
      if (!isNaN(day)) {
        ddResult = String(clampDay(day, month, year)).padStart(2, "0");
      }
    }

    let result = ddResult;

    if (mmRaw !== undefined) {
      let mmResult = mmRaw;

      if (mmRaw.length === 2) {
        const month = parseInt(mmRaw, 10);
        if (!isNaN(month)) {
          mmResult = String(clampMonth(month)).padStart(2, "0");

          const day = parseInt(ddResult, 10);
          const year =
            yyyyRaw && yyyyRaw.length === 4 ? parseInt(yyyyRaw, 10) : undefined;
          if (!isNaN(day)) {
            ddResult = String(
              clampDay(day, parseInt(mmResult, 10), year),
            ).padStart(2, "0");
            result = ddResult;
          }
        }
      }

      result += "/" + mmResult;

      if (yyyyRaw !== undefined) {
        result += "/" + yyyyRaw;

        if (yyyyRaw.length === 4) {
          const year = parseInt(yyyyRaw, 10);
          const month = parseInt(mmResult, 10);
          const day = parseInt(ddResult, 10);
          if (!isNaN(year) && !isNaN(month) && !isNaN(day)) {
            const clampedDay = String(clampDay(day, month, year)).padStart(
              2,
              "0",
            );
            result = clampedDay + "/" + mmResult + "/" + yyyyRaw;
          }
        }
      }
    }

    if ((result.length === 2 || result.length === 5) && !result.endsWith("/")) {
      result += "/";
    }

    setInputValue(result);

    if (result.length === 10) {
      const isFullFormat = /^\d{2}\/\d{2}\/\d{4}$/.test(result);
      if (isFullFormat) {
        const parsed = parse(result, "dd/MM/yyyy", new Date());
        onChange(
          isValid(parsed) && !isBlockedDate(parsed) ? parsed : undefined,
        );
      } else {
        onChange(undefined);
      }
    } else {
      onChange(undefined);
    }
  }

  function handleCalendarSelect(date: Date | undefined) {
    if (date && isBlockedDate(date)) {
      return;
    }

    onChange(date);
    setInputValue(date ? format(date, "dd/MM/yyyy") : "");
    setOpen(false);
  }

  return (
    <Popover open={open} onOpenChange={setOpen}>
      <ButtonGroup className={cn("w-52", className)}>
        <Input
          {...inputProps}
          value={inputValue}
          onChange={handleInputChange}
          placeholder={placeholder}
          className="h-9 shadow-none focus-visible:ring-0"
        />
        <PopoverTrigger
          render={
            <Button
              variant="outline"
              className="h-9 w-9 shrink-0 shadow-none"
              aria-label="Open date picker"
            />
          }
        >
          <CalendarIcon className="size-4 text-foreground stroke-3" />
        </PopoverTrigger>
      </ButtonGroup>

      <PopoverContent
        align="start"
        sideOffset={0}
        className="w-auto rounded-t-none border-border p-0 shadow-none"
      >
        <Calendar
          mode="single"
          selected={value}
          onSelect={handleCalendarSelect}
          disabled={isBlockedDate}
        />
      </PopoverContent>
    </Popover>
  );
}
