import { useEffect, useState } from "react";

import { Spinner } from "@/components/ui/spinner";
import type { AssetHistoryQueryState } from "../types/asset.types";
import { AppPagination } from "@/shared/components/AppPagination";
import { AssetHistoryTable } from "./AssetHistoryTable";
import { useAssetHistory } from "../hooks/useAssetHistory";

export function AssetHistorySection({ assetId }: { assetId: string }) {
  const [queryState, setQueryState] = useState<AssetHistoryQueryState>({
    page: 1,
    pageSize: 5,
    assetId,
  });

  useEffect(() => {
    setQueryState({ page: 1, pageSize: 5, assetId });
  }, [assetId]);

  const { data, isPending } = useAssetHistory(queryState);

  if (isPending) return <Spinner />;

  return (
    <div>
      <AssetHistoryTable assignments={data?.items ?? []} />
      <AppPagination
        pageNumber={data?.page ?? 1}
        pageSize={data?.pageSize ?? 5}
        totalPages={data?.totalPages ?? 1}
        onPageChange={(page) => setQueryState((s) => ({ ...s, page }))}
        showPageSizeSelector={false}
        className="mt-2 justify-end"
      />
    </div>
  );
}
