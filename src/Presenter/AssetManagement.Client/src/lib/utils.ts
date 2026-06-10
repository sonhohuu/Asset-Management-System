import { clsx, type ClassValue } from "clsx"
import { twMerge } from "tailwind-merge"

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs))
}

export function toUtcDate(date: Date) {
  const currentDate = new Date();
  return new Date(date.getFullYear(),
                  date.getMonth() + 1,
                  date.getDate(),
                  currentDate.getHours(),
                  currentDate.getMinutes(),
                  currentDate.getSeconds(),
                  currentDate.getMilliseconds());
}
