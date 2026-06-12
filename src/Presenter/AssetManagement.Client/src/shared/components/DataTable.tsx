import type { ReactNode } from "react";
import { ChevronsUpDown, ChevronDown, ChevronUp } from "lucide-react";

import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

import { cn } from "@/lib/utils";

export type SortDirection = "asc" | "desc";

export type SortState = {
  column: string;
  direction: SortDirection;
};

export type ColumnDefinition<TData> = {
  key: keyof TData | string;
  header: string;
  sortable?: boolean;
  showHeaderBorder?: boolean;
  width?: string;
  className?: string;
  headerClassName?: string;
  testId?: string;
  render?: (row: TData, rowIndex: number) => ReactNode;
};

type DataTableProps<TData> = {
  data: TData[];
  columns: ColumnDefinition<TData>[];
  rowKey: (row: TData) => string;

  sort?: SortState;
  onSort?: (sort: SortState | undefined) => void;

  onRowClick?: (row: TData) => void;

  className?: string;
  containerClassName?: string;
  stickyHeader?: boolean;
  emptyMessage?: string;
  testId?: string;
};

export function DataTable<TData>({
  data,
  columns,
  rowKey,
  sort,
  onSort,
  onRowClick,
  className,
  containerClassName,
  stickyHeader = false,
  emptyMessage = "no data found.",
  testId,
}: Readonly<DataTableProps<TData>>) {
  function getNextSort(column: string): SortState | undefined {
    if (sort?.column !== column) {
      return { column, direction: "asc" };
    }
    return {
      column,
      direction: sort.direction === "asc" ? "desc" : "asc",
    };
  }

  function renderSortIcon(column: ColumnDefinition<TData>) {
    if (!column.sortable) {
      return null;
    }

    if (sort?.column !== column.key) {
      return <ChevronsUpDown className="size-4 text-foreground" />;
    }

    if (sort.direction === "asc") {
      return <ChevronUp className="size-4 text-foreground" />;
    }

    return <ChevronDown className="size-4 text-foreground" />;
  }

  return (
    <Table
      data-testid={testId}
      containerClassName={containerClassName}
      className={cn(
        "min-w-max border-separate border-spacing-x-4 border-spacing-y-0",
        className,
      )}
    >
      <TableHeader>
        <TableRow className="border-0 hover:bg-transparent">
          {columns.map((column, index) => {
            const isLastColumn = index === columns.length - 1;
            const showHeaderBorder = column.showHeaderBorder ?? true;

            return (
              <TableHead
                key={String(column.key)}
                data-testid={column.testId}
                style={{ width: column.width }}
                className={cn(
                  "h-8 px-0 pb-1 align-bottom text-sm font-semibold text-foreground",
                  stickyHeader && "sticky top-0 z-10 bg-white",
                  showHeaderBorder && "border-b-2 border-zinc-600",
                  isLastColumn && showHeaderBorder && "border-b-0",
                  column.sortable && "cursor-pointer select-none",
                  column.headerClassName,
                )}
                onClick={() => {
                  if (!column.sortable || !onSort) {
                    return;
                  }

                  onSort(getNextSort(String(column.key)));
                }}
              >
                <div className="flex items-center gap-1">
                  <span>{column.header}</span>
                  {renderSortIcon(column)}
                </div>
              </TableHead>
            );
          })}
        </TableRow>
      </TableHeader>

      <TableBody>
        {data.length === 0 ? (
          <TableRow className="border-0 hover:bg-transparent">
            <TableCell
              colSpan={columns.length}
              className="py-8 text-center text-muted-foreground"
            >
              {emptyMessage}
            </TableCell>
          </TableRow>
        ) : (
          data.map((row, rowIndex) => (
            <TableRow
              key={rowKey(row)}
              data-testid={"data__" + rowKey(row)}
              onClick={() => onRowClick?.(row)}
              className={cn(
                "border-0 hover:bg-transparent",
                onRowClick && "cursor-pointer",
              )}
            >
              {columns.map((column, index) => {
                const isLastColumn = index === columns.length - 1;

                return (
                  <TableCell
                    key={String(column.key)}
                    className={cn(
                      "h-7 border-b border-zinc-300 px-0 py-1 align-middle text-sm text-foreground",
                      isLastColumn && "border-b-0",
                      column.className,
                    )}
                  >
                    {column.render
                      ? column.render(row, rowIndex)
                      : String(row[column.key as keyof TData] ?? "")}
                  </TableCell>
                );
              })}
            </TableRow>
          ))
        )}
      </TableBody>
    </Table>
  );
}
