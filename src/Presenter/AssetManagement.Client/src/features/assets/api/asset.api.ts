import { apiClient } from "@/api/client";
import type { GetAssetListParams, AssetListItem } from "../types/asset.types";
import type { PagedResult } from "@/shared/types/paged.types";
import type { Paginate } from "@/shared/types/paginate";

export const assetApi = {
  async getAssets(params: GetAssetListParams): Promise<PagedResult<AssetListItem>> {
    const { data: apiResponse } = await apiClient.get<{ data: Paginate<AssetListItem> }>(
      "/assets",
      {
        params,
        paramsSerializer: (p) =>
          Object.entries(p)
            .flatMap(([k, v]) =>
              Array.isArray(v)
                ? v.map((item) => `${encodeURIComponent(k)}=${encodeURIComponent(item)}`)
                : v != null ? [`${encodeURIComponent(k)}=${encodeURIComponent(v)}`] : [],
            )
            .join("&"),
      },
    );
    const p = apiResponse.data;
    return {
      items:      p.items,
      page:       p.page,
      pageSize:   p.size,
      totalCount: p.total,
      totalPages: p.totalPages,
    };
  },
};
