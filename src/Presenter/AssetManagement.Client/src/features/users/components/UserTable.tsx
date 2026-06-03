import { DataTable, type SortState } from "@/shared/components/DataTable";
import type { UserQueryState, UserRow } from "../types/user.types";
import { createUserTableColumns } from "../constants/userTableColumns";

type UserTableProps = {
  users: UserRow[];
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  onRowClick: (user: UserRow) => void;
  returnState?: UserQueryState;
  className?: string;
};

export function UserTable({
  users,
  sort,
  onSort,
  onRowClick,
  returnState,
  className,
}: Readonly<UserTableProps>) {
  return (
    <DataTable
      data={users}
      columns={createUserTableColumns(returnState)}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={onRowClick}
      emptyMessage="No users found."
      className={className}
    />
  );
}
