import { useEffect, useState } from "react";
import { toast } from "sonner";

import { AppPage } from "@/shared/components/AppPage";

import { userApi } from "@/features/users/api/user.api";
import { UserFilters } from "@/features/users/components/UserFilters";
import { UserTable } from "@/features/users/components/UserTable";

import type {
  GetUsersRequest,
  UserRole,
  UserRow,
} from "@/features/users/types/user.types";
import type { PagedResult } from "@/shared/types/paged.types";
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

  const [result, setResult] = useState<PagedResult<UserRow>>({
    items: [],
    page: 1,
    pageSize: 5,
    totalCount: 0,
    totalPages: 0,
  });

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortOrder
      ? {
          column: queryState.sortBy,
          direction: queryState.sortOrder,
        }
      : undefined;

  useEffect(() => {
    async function loadUsers() {
      const response = await userApi.getUsers({
        search: queryState.search,
        type: queryState.types.length === 1 ? queryState.types[0] : undefined,
        sortBy: queryState.sortBy,
        sortDir: queryState.sortOrder,
        page: queryState.page,
        pageSize: queryState.pageSize,
      });
      setResult(response);
    }

    loadUsers();
  }, [queryState]);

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
        users={result.items}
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
    </AppPage>
  );
}
