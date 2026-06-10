import { useState } from "react";
import { format } from "date-fns";

import { AppPage } from "@/shared/components/AppPage";
import { AppPagination } from "@/shared/components/AppPagination";
import { Spinner } from "@/components/ui/spinner";
import type { SortState } from "@/shared/components/DataTable";

import {
  DEFAULT_ASSIGNMENT_STATES,
  ASSIGNMENT_STATE_LABEL_TO_API,
} from "./constants/assignmentStateLabels";
import { useAssignments } from "./hooks/useAssignments";
import { useGetAssignment } from "./hooks/useGetAssignment";
import { AssignmentDetailDialog } from "./components/AssignmentDetailDialog";
import { AssignmentFilters } from "./components/AssignmentFilters";
import { AssignmentTable } from "./components/AssignmentTable";
import type { AssignmentQueryState } from "./types/assignment.types";

const DEFAULT_QUERY_STATE: AssignmentQueryState = {
  search: "",
  states: DEFAULT_ASSIGNMENT_STATES,
  assignedDate: undefined,
  sortBy: "assignedDate",
  sortDir: "desc",
  page: 1,
  pageSize: 5,
};

export function ManageAssignmentPage() {
  const [searchInput, setSearchInput] = useState("");
  const [queryState, setQueryState] =
    useState<AssignmentQueryState>(DEFAULT_QUERY_STATE);

  const [selectedAssignmentId, setSelectedAssignmentId] = useState<string | null>(null);
  const [isDetailOpen, setIsDetailOpen] = useState(false);

  const {
    data: selectedAssignment,
    isPending: isDetailLoading,
    error: detailError,
  } = useGetAssignment(selectedAssignmentId ?? "");

  const apiStates = queryState.states
    .map((label) => ASSIGNMENT_STATE_LABEL_TO_API[label])
    .filter(Boolean);

  const {
    data: result,
    isPending,
    isError,
    isSuccess,
    error,
  } = useAssignments({
    search: queryState.search || undefined,
    states: apiStates.length > 0 ? apiStates : undefined,
    assignedDate: queryState.assignedDate
      ? format(queryState.assignedDate, "yyyy-MM-dd")
      : undefined,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortDir,
    page: queryState.page,
    pageSize: queryState.pageSize,
  });

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortDir
      ? { column: queryState.sortBy, direction: queryState.sortDir }
      : undefined;

  function handleSearchSubmit() {
    setQueryState((s) => ({ ...s, search: searchInput.trim(), page: 1 }));
  }

  function handleSortChange(nextSort: SortState | undefined) {
    const resolved = nextSort ?? {
      column: DEFAULT_QUERY_STATE.sortBy!,
      direction: DEFAULT_QUERY_STATE.sortDir!,
    };
    setQueryState((s) => ({
      ...s,
      sortBy: resolved.column,
      sortDir: resolved.direction,
      page: 1,
    }));
  }

  return (
    <AppPage title="Manage Assignment" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">
        Assignment List
      </h1>

      <AssignmentFilters
        search={searchInput}
        selectedStates={queryState.states}
        assignedDate={queryState.assignedDate}
        onSearchChange={setSearchInput}
        onSearchSubmit={handleSearchSubmit}
        onStatesChange={(v) =>
          setQueryState((s) => ({ ...s, states: v, page: 1 }))
        }
        onAssignedDateChange={(date) =>
          setQueryState((s) => ({ ...s, assignedDate: date, page: 1 }))
        }
        className="mb-4"
      />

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
          <AssignmentTable
            assignments={result.items}
            page={result.page}
            pageSize={result.pageSize}
            sort={sort}
            onSort={handleSortChange}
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
