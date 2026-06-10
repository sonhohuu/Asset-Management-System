import { DataTable, type SortState } from "@/shared/components/DataTable";

import { createAssignmentTableColumns } from "../constants/assignmentTableColumns";
import type { AssignmentListItem } from "../types/assignment.types";

type AssignmentTableProps = {
  assignments: AssignmentListItem[];
  page: number;
  pageSize: number;
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  onRowClick?: (assignment: AssignmentListItem) => void;
  className?: string;
};

export function AssignmentTable({
  assignments,
  page,
  pageSize,
  sort,
  onSort,
  onRowClick,
  className,
}: Readonly<AssignmentTableProps>) {
  return (
    <DataTable
      data={assignments}
      columns={createAssignmentTableColumns(page, pageSize)}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={onRowClick}
      emptyMessage="No assignments found."
      className={className}
    />
  );
}
