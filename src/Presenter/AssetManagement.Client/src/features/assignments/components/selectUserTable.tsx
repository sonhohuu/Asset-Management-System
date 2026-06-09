import { DataTable, type SortState } from "@/shared/components/DataTable";
import type { UserRow } from "../../users/types/user.types";
import { selectUserTableColumns } from "../constants/userTableColumn"; 

type UserTableProps = {
  users: UserRow[];
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  selectedUserId: string | null;
  onSelectUser: (user: UserRow | null) => void;
  className?: string;
};

export function SelectUserTable({
  users,
  sort,
  onSort,
  selectedUserId,
  onSelectUser,
  className,
}: Readonly<UserTableProps>) {
  return (
    <DataTable
      data={users}
      columns={selectUserTableColumns({
        selectedUserId,
        onSelectUser,
      })}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={(user) => onSelectUser(user)}
      emptyMessage="No users found."
      className={className}
    />
  );
}
