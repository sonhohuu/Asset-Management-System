import { useQuery } from "@tanstack/react-query";

import type { AssetHistoryQueryState } from "../types/asset.types";
import { assetApi } from "../api/asset.api";

export function useAssetHistory(params: AssetHistoryQueryState) {
  return useQuery({
    queryKey: ["assetHistory", params.assetId, params.page, params.pageSize],
    queryFn: () => assetApi.getAssetHistory(params),
    enabled: !!params.assetId,
  });
}