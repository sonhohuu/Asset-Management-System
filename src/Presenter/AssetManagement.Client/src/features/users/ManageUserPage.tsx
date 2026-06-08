import { useEffect, useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";

import { AppPage } from "@/shared/components/AppPage";

import { UserFilters } from "@/features/users/components/UserFilters";
import { UserDetailDialog } from "@/features/users/components/UserDetailDialog";
import { UserTable } from "@/features/users/components/UserTable";
import { useGetUser } from "@/features/users/hooks/useGetUser";
import { useUsers } from "@/features/users/hooks/useUsers";

import type {
  GetUsersRequest,
  UserQueryState,
  UserRole,
} from "@/features/users/types/user.types";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";
import { Spinner } from "@/components/ui/spinner";

const DEFAULT_QUERY_STATE: UserQueryState = {
  search: "",
  types: [],
  sortBy: "joinedDate",
  sortOrder: "desc",
  page: 1,
  pageSize: 5,
};

export function ManageUserPage() {
  const location = useLocation();
  const navigate = useNavigate();

  const locationState = location.state as {
    newUser?: boolean;
    returnState?: UserQueryState;
  } | null;

  const incomingReturnState = locationState?.returnState;

  const [searchInput, setSearchInput] = useState(
    incomingReturnState?.search ?? "",
  );

  const postCreateQueryState: UserQueryState = {
    ...DEFAULT_QUERY_STATE,
    sortBy: "createdDate",
    sortOrder: "desc",
  };

  const [queryState, setQueryState] = useState<UserQueryState>(
    incomingReturnState ??
      (locationState?.newUser ? postCreateQueryState : DEFAULT_QUERY_STATE),
  );

  // Keep current history entry up to date so browser back button restores filters.
  useEffect(() => {
    navigate(location.pathname, {
      replace: true,
      state: { returnState: queryState },
    });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [queryState]);

  const {
    data: result,
    isPending,
    isError,
    isSuccess,
    error,
  } = useUsers({
    search: queryState.search || undefined,
    type: queryState.types.length === 1 ? queryState.types[0] : undefined,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortOrder,
    page: queryState.page,
    pageSize: queryState.pageSize,
  });

  const [selectedUserId, setSelectedUserId] = useState<string | null>(null);
  const [isDetailOpen, setIsDetailOpen] = useState(false);
  const {
    data: selectedUser,
    isPending: isDetailLoading,
    error: detailError,
  } = useGetUser(selectedUserId ?? "");

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortOrder
      ? {
          column: queryState.sortBy,
          direction: queryState.sortOrder,
        }
      : undefined;

  function handleSearchSubmit() {
    setQueryState((current) => ({
      ...current,
      search: searchInput.trim(),
      page: 1,
    }));
  }

  function handleRoleChange(types: UserRole[]) {
    setQueryState((current) => ({
      ...current,
      types,
      page: 1,
    }));
  }

  function handleSortChange(nextSort: SortState | undefined) {
    const resolved = nextSort ?? {
      column: DEFAULT_QUERY_STATE.sortBy!,
      direction: DEFAULT_QUERY_STATE.sortOrder!,
    };
    setQueryState((current) => ({
      ...current,
      sortBy: resolved.column as GetUsersRequest["sortBy"],
      sortOrder: resolved.direction,
      page: 1,
    }));
  }

  function handlePageChange(page: number) {
    setQueryState((current) => ({
      ...current,
      page,
    }));
  }

  return (
    <AppPage title="Manage User" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">User List</h1>

      <UserFilters
        search={searchInput}
        roles={queryState.types}
        onSearchChange={setSearchInput}
        onSearchSubmit={handleSearchSubmit}
        onRolesChange={handleRoleChange}
        className="mb-4"
      />

      {isPending && (
        <div className="flex items-center justify-center py-20">
          <Spinner className="mr-2" />
          <p className="text-muted-foreground">Loading users...</p>
        </div>
      )}

      {isError && (
        <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
          <p className="font-medium text-destructive">Failed to load users.</p>

          <p className="mt-1 text-sm text-muted-foreground">
            {error instanceof Error
              ? error.message
              : "Unexpected error occurred."}
          </p>
        </div>
      )}

      {isSuccess && (
        <>
          <UserTable
            users={result.items}
            sort={sort}
            onSort={handleSortChange}
            onRowClick={(user) => {
              setSelectedUserId(user.id);
              setIsDetailOpen(true);
            }}
            returnState={queryState}
            className="mb-8"
          />

          <AppPagination
            pageNumber={result.page}
            pageSize={result.pageSize}
            totalPages={result.totalPages}
            onPageChange={handlePageChange}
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

      <UserDetailDialog
        open={isDetailOpen}
        user={selectedUser ?? null}
        onClose={() => setIsDetailOpen(false)}
        onCloseComplete={() => setSelectedUserId(null)}
        isLoading={isDetailLoading}
        error={detailError instanceof Error ? detailError : null}
      />
    </AppPage>
  );
}
