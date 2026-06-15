import {
  Pagination,
  PaginationContent,
  PaginationEllipsis,
  PaginationItem,
} from "@/components/ui/pagination";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

type AppPaginationProps = {
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  onPageChange: (pageNumber: number) => void;
  onPageSizeChange?: (pageSize: number) => void;
  showPageSizeSelector?: boolean;
  className?: string;
};

const pageSizeOptions = [5, 10, 20, 50];

function getVisiblePages(pageNumber: number, totalPages: number) {
  if (totalPages <= 7) {
    return Array.from({ length: totalPages }, (_, index) => index + 1);
  }

  if (pageNumber <= 4) {
    return [1, 2, 3, 4, 5, "...", totalPages] as const;
  }

  if (pageNumber >= totalPages - 3) {
    return [
      1,
      "...",
      totalPages - 4,
      totalPages - 3,
      totalPages - 2,
      totalPages - 1,
      totalPages,
    ] as const;
  }

  return [
    1,
    "...",
    pageNumber - 1,
    pageNumber,
    pageNumber + 1,
    "...",
    totalPages,
  ] as const;
}

export function AppPagination({
  pageNumber,
  pageSize,
  totalPages,
  onPageChange,
  onPageSizeChange,
  showPageSizeSelector = true,
  className,
}: Readonly<AppPaginationProps>) {
  const visiblePages = getVisiblePages(pageNumber, totalPages);
  const canGoPrevious = pageNumber > 1;
  const canGoNext = pageNumber < totalPages;

  return (
    <div
      className={cn(
        "flex flex-wrap items-center justify-between space-x-4",
        className,
      )}
    >
      {showPageSizeSelector && (
        <div className="flex flex-row items-center gap-2">
          <span className="text-sm text-muted-foreground">Rows per page</span>

          <Select
            value={pageSize}
            onValueChange={(value) => onPageSizeChange?.(Number(value))}
          >
            <SelectTrigger data-testid="pageSizeBtn" className="h-9 w-20 border-zinc-300 shadow-none">
              <SelectValue />
            </SelectTrigger>

            <SelectContent className="w-20">
              {pageSizeOptions.map((option) => (
                <SelectItem key={option} value={option}>
                  {option}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>
      )}

      <Pagination className="mx-0 w-fit">
        <PaginationContent className="gap-0">
          <PaginationItem>
            <Button
              type="button"
              variant="outline"
              disabled={!canGoPrevious}
              onClick={() => onPageChange(pageNumber - 1)}
              data-testid="paginationPrev"
              className="h-9 rounded-none rounded-l-md border-zinc-300 px-3 text-primary disabled:text-muted-foreground disabled:opacity-60"
            >
              Previous
            </Button>
          </PaginationItem>

          {visiblePages.map((page, index) => {
            if (page === "...") {
              return (
                <PaginationItem key={`ellipsis-${index}`}>
                  <div className="flex h-9 min-w-9 items-center justify-center border border-l-0 border-zinc-300 px-3 text-primary">
                    <PaginationEllipsis className="size-auto" />
                  </div>
                </PaginationItem>
              );
            }

            const isActive = page === pageNumber;

            return (
              <PaginationItem key={page}>
                <Button
                  type="button"
                  variant={isActive ? "default" : "outline"}
                  onClick={() => onPageChange(page)}
                  data-testid={"page__" + page}
                  className={cn(
                    "h-9 min-w-9 rounded-none border-zinc-300 px-3",
                    "border-l-0",
                    isActive
                      ? "bg-primary text-primary-foreground hover:bg-primary"
                      : "bg-background text-primary hover:bg-primary/10",
                  )}
                >
                  {page}
                </Button>
              </PaginationItem>
            );
          })}

          <PaginationItem>
            <Button
              type="button"
              variant="outline"
              disabled={!canGoNext}
              onClick={() => onPageChange(pageNumber + 1)}
              data-testid="paginationNext"
              className="h-9 rounded-none rounded-r-md border-l-0 border-zinc-300 px-3 text-primary disabled:text-muted-foreground disabled:opacity-60"
            >
              Next
            </Button>
          </PaginationItem>
        </PaginationContent>
      </Pagination>
    </div>
  );
}
