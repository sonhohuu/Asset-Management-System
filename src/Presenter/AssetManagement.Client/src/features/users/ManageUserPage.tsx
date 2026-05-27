import { useState } from "react";
import { toast } from "sonner";

import { AppPage } from "@/shared/components/AppPage";

import { UserFilters } from "@/features/users/components/UserFilters";
import { UserTable } from "@/features/users/components/UserTable";
import { useUsers } from "@/features/users/hooks/useUsers";

import type {
  GetUsersRequest,
  UserRole,
} from "@/features/users/types/user.types";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";

type UserQueryState = {
  search: string;
  types: UserRole[];
  sortBy?: GetUsersRequest["sortBy"];
  sortOrder?: GetUsersRequest["sortDir"];
  page: number;
  pageSize: number;
};

export function ManageUserPage() {
  const [queryState, setQueryState] = useState<UserQueryState>({
    search: "",
    types: [],
    sortBy: "joinedDate",
    sortOrder: "desc",
    page: 1,
    pageSize: 5,
  });

  const { data: result, isError } = useUsers({
    search: queryState.search || undefined,
    type: queryState.types.length === 1 ? queryState.types[0] : undefined,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortOrder,
    page: queryState.page,
    pageSize: queryState.pageSize,
  });

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortOrder
      ? {
          column: queryState.sortBy,
          direction: queryState.sortOrder,
        }
      : undefined;

  function handleSearchChange(search: string) {
    setQueryState((current) => ({
      ...current,
      search,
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

  if (isError) {
    return (
      <AppPage title="Manage User" className="px-10 py-12">
        <p className="text-destructive">Failed to load users.</p>
      </AppPage>
    );
  }

  return (
    <AppPage title="Manage User" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">User List</h1>

      <UserFilters
        search={queryState.search ?? ""}
        roles={queryState.types}
        onSearchChange={handleSearchChange}
        onRolesChange={handleRoleChange}
        className="mb-4"
      />

      <UserTable
        users={result?.items ?? []}
        sort={sort}
        onSort={handleSortChange}
        onRowClick={(user) => {
          toast.info("User details", {
            description: `${user.fullName} (${user.username})`,
          });
        }}
        className="mb-8"
      />

      <AppPagination
        pageNumber={result?.page ?? 1}
        pageSize={result?.pageSize ?? queryState.pageSize}
        totalPages={result?.totalPages ?? 0}
        onPageChange={handlePageChange}
        onPageSizeChange={(pageSize) =>
          setQueryState((current) => ({
            ...current,
            pageSize,
            page: 1,
          }))
        }
      />
    </AppPage>
  );
}
