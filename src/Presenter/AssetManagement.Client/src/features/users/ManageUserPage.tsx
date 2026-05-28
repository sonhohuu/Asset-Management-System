import { useState } from "react";

import { AppPage } from "@/shared/components/AppPage";

import { UserFilters } from "@/features/users/components/UserFilters";
import { UserDetailModal } from "@/features/users/components/UserDetailModal";
import { UserTable } from "@/features/users/components/UserTable";
import { useGetUser } from "@/features/users/hooks/useGetUser";
import { useUsers } from "@/features/users/hooks/useUsers";

import type {
  GetUsersRequest,
  UserRole,
} from "@/features/users/types/user.types";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";
import { Spinner } from "@/components/ui/spinner";

type UserQueryState = {
  search: string;
  types: UserRole[];
  sortBy?: GetUsersRequest["sortBy"];
  sortOrder?: GetUsersRequest["sortDir"];
  page: number;
  pageSize: number;
};

export function ManageUserPage() {
  const [searchInput, setSearchInput] = useState("");

  const [queryState, setQueryState] = useState<UserQueryState>({
    search: "",
    types: [],
    sortBy: "joinedDate",
    sortOrder: "desc",
    page: 1,
    pageSize: 5,
  });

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

  function handleCloseDetailModal() {
    setIsDetailOpen(false);
    setSelectedUserId(null);
  }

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
    setQueryState((current) => ({
      ...current,
      sortBy: nextSort?.column as GetUsersRequest["sortBy"],
      sortOrder: nextSort?.direction,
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

      {isDetailOpen && isDetailLoading && (
        <p className="mt-2 text-sm text-gray-500">Loading user detail...</p>
      )}
      {isDetailOpen && detailError && (
        <p className="mt-2 text-sm text-red-500">{detailError.message}</p>
      )}

      <UserDetailModal
        open={isDetailOpen}
        user={selectedUser ?? null}
        onClose={handleCloseDetailModal}
      />
    </AppPage>
  );
}
