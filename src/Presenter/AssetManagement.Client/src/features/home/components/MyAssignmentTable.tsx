import { DataTable, type SortState } from "@/shared/components/DataTable";

import type { MyAssignmentListItem } from "../types/myAssignment.types";
import { createMyAssignmentTableColumns } from "../constants/myAssignmentTableColumns";

type MyAssignmentTableProps = {
  assignments: MyAssignmentListItem[];
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  onRowClick: (assignment: MyAssignmentListItem) => void;
  className?: string;
};

export function MyAssignmentTable({
  assignments,
  sort,
  onSort,
  onRowClick,
  className,
}: Readonly<MyAssignmentTableProps>) {
  return (
    <DataTable
      data={assignments}
      columns={createMyAssignmentTableColumns()}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={onRowClick}
      emptyMessage="No assignments found."
      className={className}
    />
  );
}
