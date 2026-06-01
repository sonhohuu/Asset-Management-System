import { DataTable, type SortState } from "@/shared/components/DataTable";
import type { AssetListItem } from "../types/asset.types";
import { assetTableColumns } from "../constants/assetTableColumns";

type AssetTableProps = {
  assets: AssetListItem[];
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  onRowClick: (asset: AssetListItem) => void;
  className?: string;
};

export function AssetTable({
  assets,
  sort,
  onSort,
  onRowClick,
  className,
}: Readonly<AssetTableProps>) {
  return (
    <DataTable
      data={assets}
      columns={assetTableColumns}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={onRowClick}
      emptyMessage="no data found."
      className={className}
    />
  );
}
