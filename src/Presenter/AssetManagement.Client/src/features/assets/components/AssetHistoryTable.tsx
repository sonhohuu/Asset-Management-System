import { DataTable } from "@/shared/components/DataTable";
import type { HistoricalAssignment } from "../types/asset.types";
import { assetHistoryTableColumns as historyColumns } from "../constants/assetHistoryTableColumns";

export function AssetHistoryTable({
  assignments,
}: {
  assignments: HistoricalAssignment[];
}) {
  if (!assignments || assignments.length === 0) {
    return (
      <span className="text-muted-foreground text-sm">
        No historical assignments.
      </span>
    );
  }

  return (
    <DataTable
      data={assignments}
      columns={historyColumns}
      rowKey={(row) => row.id}
      emptyMessage="No historical assignments."
      className="w-full"
      containerClassName="-mx-4"
    />
  );
}
