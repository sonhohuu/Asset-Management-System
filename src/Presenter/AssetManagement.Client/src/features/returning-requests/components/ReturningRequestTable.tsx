import { DataTable, type SortState } from "@/shared/components/DataTable";

import { createReturningRequestTableColumns } from "../constants/returningRequestTableColumns";
import type { ReturningRequestListItem } from "../types/returningRequest.types";

type ReturningRequestTableProps = {
  requests: ReturningRequestListItem[];
  page: number;
  pageSize: number;
  sort: SortState;
  onSort: (sort: SortState | undefined) => void;
  className?: string;
};

export function ReturningRequestTable({
  requests,
  page,
  pageSize,
  sort,
  onSort,
  className,
}: Readonly<ReturningRequestTableProps>) {
  return (
    <DataTable
      data={requests}
      columns={createReturningRequestTableColumns(page, pageSize)}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      emptyMessage="No data found."
      className={className}
      testId="returningRequestTable"
    />
  );
}
