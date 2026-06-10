import { useState } from "react";

import { Spinner } from "@/components/ui/spinner";
import { AppPage } from "@/shared/components/AppPage";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";
import { AssignmentDetailDialog } from "@/features/assignments/components/AssignmentDetailDialog";

import { MyAssignmentTable } from "./components/MyAssignmentTable";
import { useMyAssignments } from "./hooks/useMyAssignments";
import { useGetMyAssignment } from "./hooks/useGetMyAssignment";
import type { MyAssignmentQueryState } from "./types/myAssignment.types";

const DEFAULT_QUERY_STATE: MyAssignmentQueryState = {
  sortBy: "assignedDate",
  sortDir: "asc",
  page: 1,
  pageSize: 5,
};

export function HomePage() {
  const [queryState, setQueryState] =
    useState<MyAssignmentQueryState>(DEFAULT_QUERY_STATE);
  const [selectedAssignmentId, setSelectedAssignmentId] = useState<
    string | null
  >(null);
  const [isDetailOpen, setIsDetailOpen] = useState(false);

  const {
    data: result,
    isPending,
    isError,
    isSuccess,
    error,
  } = useMyAssignments({
    page: queryState.page,
    pageSize: queryState.pageSize,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortDir,
  });

  const {
    data: selectedAssignment,
    isPending: isDetailLoading,
    error: detailError,
  } = useGetMyAssignment(selectedAssignmentId ?? "");

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortDir
      ? { column: queryState.sortBy, direction: queryState.sortDir }
      : undefined;

  return (
    <AppPage title="Home" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">My Assignment</h1>

      {isPending && (
        <div className="flex items-center justify-center py-20">
          <Spinner className="mr-2" />
          <p className="text-muted-foreground">Loading assignments...</p>
        </div>
      )}

      {isError && (
        <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
          <p className="font-medium text-destructive">
            Failed to load assignments.
          </p>
          <p className="mt-1 text-sm text-muted-foreground">
            {error instanceof Error
              ? error.message
              : "Unexpected error occurred."}
          </p>
        </div>
      )}

      {isSuccess && (
        <>
          <MyAssignmentTable
            assignments={result.items}
            sort={sort}
            onSort={(nextSort) => {
              setQueryState((s) => ({
                ...s,
                sortBy: nextSort?.column,
                sortDir: nextSort?.direction,
                page: 1,
              }));
            }}
            onRowClick={(assignment) => {
              setSelectedAssignmentId(assignment.id);
              setIsDetailOpen(true);
            }}
            className="mb-8"
          />
          <AppPagination
            pageNumber={result.page}
            pageSize={result.pageSize}
            totalPages={result.totalPages}
            onPageChange={(page) => setQueryState((s) => ({ ...s, page }))}
            onPageSizeChange={(pageSize) =>
              setQueryState((s) => ({ ...s, pageSize, page: 1 }))
            }
          />
        </>
      )}

      <AssignmentDetailDialog
        open={isDetailOpen}
        assignment={selectedAssignment ?? null}
        onClose={() => setIsDetailOpen(false)}
        onCloseComplete={() => setSelectedAssignmentId(null)}
        isLoading={isDetailLoading}
        error={detailError instanceof Error ? detailError : null}
      />
    </AppPage>
  );
}
