// import { CalendarIcon } from "lucide-react";

// import { Button } from "@/components/ui/button";
// import {
//   DropdownMenu,
//   DropdownMenuContent,
//   DropdownMenuTrigger,
// } from "@/components/ui/dropdown-menu";
// import { cn } from "@/lib/utils";

// type DateFilterProps = {
//   label: string;
//   value?: Date;
//   onChange: (date: Date | undefined) => void;
//   className?: string;
// };

// const weekDays = ["S", "M", "T", "W", "T", "F", "S"];

// export function DateFilter({
//   label,
//   value,
//   onChange,
//   className,
// }: Readonly<DateFilterProps>) {
//   const currentDate = value ?? new Date();
//   const year = currentDate.getFullYear();
//   const month = currentDate.getMonth();

//   const monthName = currentDate.toLocaleString("en-US", {
//     month: "long",
//   });

//   const firstDayOfMonth = new Date(year, month, 1);
//   const firstWeekday = firstDayOfMonth.getDay();
//   const daysInMonth = new Date(year, month + 1, 0).getDate();
//   const daysInPreviousMonth = new Date(year, month, 0).getDate();

//   const calendarDays = Array.from({ length: 42 }, (_, index) => {
//     const dayNumber = index - firstWeekday + 1;

//     if (dayNumber < 1) {
//       return {
//         day: daysInPreviousMonth + dayNumber,
//         currentMonth: false,
//         date: new Date(year, month - 1, daysInPreviousMonth + dayNumber),
//       };
//     }

//     if (dayNumber > daysInMonth) {
//       return {
//         day: dayNumber - daysInMonth,
//         currentMonth: false,
//         date: new Date(year, month + 1, dayNumber - daysInMonth),
//       };
//     }

//     return {
//       day: dayNumber,
//       currentMonth: true,
//       date: new Date(year, month, dayNumber),
//     };
//   });

//   function isSameDay(first: Date, second?: Date) {
//     if (!second) return false;

//     return (
//       first.getFullYear() === second.getFullYear() &&
//       first.getMonth() === second.getMonth() &&
//       first.getDate() === second.getDate()
//     );
//   }

//   function formatDate(date?: Date) {
//     if (!date) return label;

//     return date.toLocaleDateString("en-GB");
//   }

//   return (
//     <DropdownMenu>
//       <DropdownMenuTrigger
//         render={
//           <Button
//             variant="outline"
//             className={cn(
//               "h-9 w-52 justify-between border-border bg-background p-0 font-normal shadow-none cursor-pointer",
//               className,
//             )}
//           />
//         }
//       >
//         <span className="px-3 text-sm text-foreground">
//           {formatDate(value)}
//         </span>

//         <span className="flex h-full w-10 items-center justify-center border-l border-border">
//           <CalendarIcon className="size-4 text-muted-foreground" />
//         </span>
//       </DropdownMenuTrigger>

//       <DropdownMenuContent
//         align="start"
//         sideOffset={0}
//         className="w-68 rounded-t-none border border-border bg-[#f5f5f5] p-0 shadow-none"
//       >
//         <div className="border-b border-border px-4 py-3 text-center text-sm font-medium">
//           {monthName} {year}
//         </div>

//         <div className="grid grid-cols-7 gap-1 px-4 pt-3 text-center text-sm text-muted-foreground">
//           {weekDays.map((day, index) => (
//             <div key={`${day}-${index}`} className="py-1">
//               {day}
//             </div>
//           ))}
//         </div>

//         <div className="grid grid-cols-7 gap-1 px-4 pb-4 pt-2 text-center text-sm">
//           {calendarDays.map((item) => {
//             const selected = isSameDay(item.date, value);

//             return (
//               <button
//                 key={item.date.toISOString()}
//                 type="button"
//                 onClick={() => onChange(item.date)}
//                 className={cn(
//                   "flex size-8 items-center justify-center rounded-md",
//                   "hover:bg-primary/10",
//                   item.currentMonth
//                     ? "text-foreground"
//                     : "text-muted-foreground/40",
//                   selected &&
//                     "bg-primary text-primary-foreground hover:bg-primary",
//                 )}
//               >
//                 {item.day}
//               </button>
//             );
//           })}
//         </div>
//       </DropdownMenuContent>
//     </DropdownMenu>
//   );
// }

// src/shared/components/DateFilter.tsx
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
