import type { Asset } from "../types/asset.types";
import { DetailDialog } from "@/shared/components/DetailDialog";
import { assetDetailFields } from "../constants/assetDetailFields";

type AssetDetailDialogProps = {
  asset: Asset | null;
  open: boolean;
  onClose: () => void;
  onCloseComplete?: () => void;
  isLoading?: boolean;
  error?: Error | null;
};

export function AssetDetailDialog({
  asset,
  open,
  onClose,
  onCloseComplete,
  isLoading,
  error,
}: Readonly<AssetDetailDialogProps>) {
  return (
    <DetailDialog
      title="Detailed Asset Information"
      open={open}
      data={asset}
      isLoading={isLoading}
      error={error}
      fields={assetDetailFields}
      onClose={onClose}
      onCloseComplete={onCloseComplete}
      className="md:max-w-2xl"
      contentClassName="w-full"
    />
  );
}
