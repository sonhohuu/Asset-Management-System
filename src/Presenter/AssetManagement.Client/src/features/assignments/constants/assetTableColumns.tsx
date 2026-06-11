import { RadioGroupItem } from "@/components/ui/radio-group";
import type { ColumnDefinition } from "@/shared/components/DataTable";
import type { AssetListItem } from "@/features/assets/types/asset.types";

export function selectAssetSelectionTableColumns(): ColumnDefinition<AssetListItem>[] {
  return [
    {
      key: "select",
      showHeaderBorder: false,
      header: "",
      width: "0px",
      className: "border-b-0",
      render: (asset: AssetListItem) => (
        <RadioGroupItem id="test-{}" value={asset.id} className="h-4 w-4 rounded-full" />
      ),
    },
    {
      key: "assetCode",
      header: "Asset Code",
      sortable: true,
    },
    {
      key: "assetName",
      header: "Asset Name",
      sortable: true,
    },
    {
      key: "category",
      header: "Category",
      sortable: true,
      showHeaderBorder: true,
      headerClassName: "border-b-2 border-zinc-600",
      className: "border-b border-zinc-300",
    },
  ];
}
