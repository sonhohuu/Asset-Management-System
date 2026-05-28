import { DataTable, type SortState } from "@/shared/components/DataTable";
import type { UserRow } from "../types/user.types";
import { userTableColumns } from "../constants/userTableColumns";

type UserTableProps = {
  users: UserRow[];
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  onRowClick: (user: UserRow) => void;
  className?: string;
};

export function UserTable({
  users,
  sort,
  onSort,
  onRowClick,
  className,
}: Readonly<UserTableProps>) {
  return (
    <DataTable
      data={users}
      columns={userTableColumns}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={onRowClick}
      emptyMessage="No users found."
      className={className}
    />
  );
}
