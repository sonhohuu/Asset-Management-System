import { DataTable, type SortState } from "@/shared/components/DataTable";
import type { AssetListItem, AssetQueryState } from "../types/asset.types";
import { createAssetTableColumns } from "../constants/assetTableColumns";

type AssetTableProps = {
  assets: AssetListItem[];
  sort?: SortState;
  onSort: (sort: SortState | undefined) => void;
  onRowClick: (asset: AssetListItem) => void;
  returnState?: AssetQueryState;
  className?: string;
};

export function AssetTable({
  assets,
  sort,
  onSort,
  onRowClick,
  returnState,
  className,
}: Readonly<AssetTableProps>) {
  return (
    <DataTable
      data={assets}
      columns={createAssetTableColumns(returnState)}
      rowKey={(row) => row.id}
      sort={sort}
      onSort={onSort}
      onRowClick={onRowClick}
      emptyMessage="no data found."
      className={className}
    />
  );
}
