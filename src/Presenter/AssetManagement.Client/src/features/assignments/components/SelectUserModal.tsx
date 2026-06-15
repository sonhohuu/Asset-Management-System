import { useEffect, useState } from "react";

import { Spinner } from "@/components/ui/spinner";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";
import { SelectionPopover } from "@/shared/components/SelectionPopover";
import { useUsers } from "@/features/users/hooks/useUsers";
import type { GetUsersRequest, UserQueryState, UserRow } from "@/features/users/types/user.types";

import { selectUserTableColumns } from "../constants/userTableColumns";

import { SelectEntityFilters } from "./SelectEntityFilters";
import { SelectEntityTable } from "./SelectEntityTable";

const DEFAULT_QUERY_STATE: UserQueryState = {
  search: "",
  types: [],
  sortBy: "fullName",
  sortOrder: "asc",
  page: 1,
  pageSize: 5,
};

type SelectUserModalProps = {
  open?: boolean;
  initialPage?: number;
  initialPageSize?: number;
  selectedUser: UserRow | null;
  onPageSizeChange?: (pageSize: number) => void;
  onSave: (user: UserRow) => void;
  onCancel: () => void;
};

export function SelectUserModal({
  open = false,
  initialPage = 1,
  initialPageSize = DEFAULT_QUERY_STATE.pageSize,
  selectedUser,
  onPageSizeChange,
  onSave,
  onCancel,
}: Readonly<SelectUserModalProps>) {
  const [searchInput, setSearchInput] = useState("");
  const [queryState, setQueryState] = useState<UserQueryState>(DEFAULT_QUERY_STATE);
  const [draftSelectedUser, setDraftSelectedUser] = useState<UserRow | null>(selectedUser);

  useEffect(() => {
    setDraftSelectedUser(selectedUser);
  }, [selectedUser]);

  useEffect(() => {
    if (!open) return;

    setQueryState((current) => ({
      ...current,
      sortBy: "fullName",
      sortOrder: "asc",
      page: initialPage,
      pageSize: initialPageSize,
    }));
  }, [initialPage, initialPageSize, open]);

  const {
    data: result,
    isPending,
    isError,
    error,
  } = useUsers({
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

  function handleSearchSubmit() {
    setQueryState((current) => ({
      ...current,
      search: searchInput.trim(),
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

  function handleSave() {
    if (!draftSelectedUser) return;
    onSave(draftSelectedUser);
  }

  return (
    <SelectionPopover
      saveId="selectUserSaveBtn"
      cancelId="cancelBtn"
      //title="Select User"
      onSave={handleSave}
      onCancel={onCancel}
      saveDisabled={isPending || isError || !draftSelectedUser}
      footerContent={
        !isPending &&
        !isError && (
          <AppPagination
            className="flex-nowrap whitespace-nowrap gap-4"
            pageNumber={result?.page ?? 1}
            pageSize={result?.pageSize ?? queryState.pageSize}
            totalPages={result?.totalPages ?? 1}
            onPageChange={handlePageChange}
            onPageSizeChange={(pageSize) => {
              onPageSizeChange?.(pageSize);
              setQueryState((current) => ({
                ...current,
                pageSize,
                page: 1,
              }));
            }}
          />
        )
      }>
      <div className="space-y-4">
        <SelectEntityFilters
          searchId="selectUserSearchTxb"
          searchButtonId="selectUserSearchBtn"
          title="Select User"
          search={searchInput}
          onSearchChange={setSearchInput}
          onSearchSubmit={handleSearchSubmit}
          className="mb-2"
        />

        {isPending && (
          <div className="flex items-center justify-center py-10">
            <Spinner className="mr-2" />
            <span>Loading users...</span>
          </div>
        )}

        {isError && (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
            <p className="font-medium text-destructive">Failed to load users.</p>
            <p className="mt-1 text-sm text-muted-foreground">
              {error instanceof Error ? error.message : "Unexpected error occurred."}
            </p>
          </div>
        )}

        {!isPending && !isError && (
          <SelectEntityTable<UserRow>
            data={result?.items ?? []}
            testId="create-assignment__select-user__table"
            columns={selectUserTableColumns()}
            rowKey={(user) => user.id}
            sort={sort}
            onSort={handleSortChange}
            selectedItemId={draftSelectedUser?.id ?? null}
            onSelectItem={setDraftSelectedUser}
            containerClassName="max-h-[22rem] overflow-y-auto pr-1"
            emptyMessage="No users found."
            className="mb-0"
          />
        )}
      </div>
    </SelectionPopover>
  );
}
