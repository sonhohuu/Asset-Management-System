import { useState } from "react";
import { format } from "date-fns";

import { Spinner } from "@/components/ui/spinner";
import { AppPage } from "@/shared/components/AppPage";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";

import { ReturningRequestFilters } from "./components/ReturningRequestFilters";
import { ReturningRequestTable } from "./components/ReturningRequestTable";
import {
  DEFAULT_RETURNING_REQUEST_STATES,
  RETURNING_REQUEST_STATE_LABEL_TO_API,
} from "./constants/returningRequestStateLabels";
import { useReturningRequests } from "./hooks/useReturningRequests";
import type { ReturningRequestQueryState } from "./types/returningRequest.types";

const DEFAULT_QUERY_STATE: ReturningRequestQueryState = {
  search: "",
  states: DEFAULT_RETURNING_REQUEST_STATES,
  returnedDate: undefined,
  sortBy: "createdDate",
  sortDir: "desc",
  page: 1,
  pageSize: 5,
};

export function RequestForReturningPage() {
  const [searchInput, setSearchInput] = useState("");
  const [queryState, setQueryState] =
    useState<ReturningRequestQueryState>(DEFAULT_QUERY_STATE);

  const apiStates = queryState.states
    .map((label) => RETURNING_REQUEST_STATE_LABEL_TO_API[label])
    .filter(Boolean);
  const result = useReturningRequests({
    search: queryState.search || undefined,
    states: apiStates.length > 0 ? apiStates : undefined,
    returnedDate: queryState.returnedDate
      ? format(queryState.returnedDate, "yyyy-MM-dd")
      : undefined,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortDir,
    page: queryState.page,
    pageSize: queryState.pageSize,
  });
  const sort: SortState = {
    column: queryState.sortBy,
    direction: queryState.sortDir,
  };

  function handleSortChange(nextSort: SortState | undefined) {
    const resolved = nextSort ?? {
      column: DEFAULT_QUERY_STATE.sortBy,
      direction: DEFAULT_QUERY_STATE.sortDir,
    };
    setQueryState((current) => ({
      ...current,
      sortBy: resolved.column,
      sortDir: resolved.direction,
      page: 1,
    }));
  }

  return (
    <AppPage title="Request for Returning" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">
        Request List
      </h1>

      <ReturningRequestFilters
        search={searchInput}
        selectedStates={queryState.states}
        returnedDate={queryState.returnedDate}
        onSearchChange={setSearchInput}
        onSearchSubmit={() =>
          setQueryState((current) => ({
            ...current,
            search: searchInput.trim(),
            page: 1,
          }))
        }
        onStatesChange={(states) =>
          setQueryState((current) => ({ ...current, states, page: 1 }))
        }
        onReturnedDateChange={(returnedDate) =>
          setQueryState((current) => ({
            ...current,
            returnedDate,
            page: 1,
          }))
        }
        className="mb-4"
      />

      {result.isPending && (
        <div className="flex items-center justify-center py-20">
          <Spinner className="mr-2" />
          <p className="text-muted-foreground">
            Loading returning requests...
          </p>
        </div>
      )}

      {result.isError && (
        <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
          <p className="font-medium text-destructive">
            Failed to load returning requests.
          </p>
          <p className="mt-1 text-sm text-muted-foreground">
            {result.error instanceof Error
              ? result.error.message
              : "Unexpected error occurred."}
          </p>
        </div>
      )}

      {result.isSuccess && (
        <>
          <ReturningRequestTable
            requests={result.data.items}
            page={result.data.page}
            pageSize={result.data.pageSize}
            sort={sort}
            onSort={handleSortChange}
            className="mb-8"
          />
          <AppPagination
            pageNumber={result.data.page}
            pageSize={result.data.pageSize}
            totalPages={result.data.totalPages}
            onPageChange={(page) =>
              setQueryState((current) => ({ ...current, page }))
            }
            onPageSizeChange={(pageSize) =>
              setQueryState((current) => ({
                ...current,
                pageSize,
                page: 1,
              }))
            }
          />
        </>
      )}
    </AppPage>
  );
}
