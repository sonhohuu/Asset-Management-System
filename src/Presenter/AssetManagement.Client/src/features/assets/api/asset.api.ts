import { apiClient } from "@/api/client";
import type { GetAssetListParams, AssetListItem } from "../types/asset.types";
import type { PagedResult } from "@/shared/types/paged.types";
import type { Paginate } from "@/shared/types/paginate";

import { format } from "date-fns";
import type {
  Asset,
  EditAssetFormValues,
} from "../types/asset.types";

const STATE_MAP: Record<string, number> = {
  Available:           0,
  NotAvailable:        1,
  Assigned:            2,
  WaitingForRecycling: 3,
  Recycled:            4,
};

const STATE_REVERSE: Record<number, string> = {
  0: "Available",
  1: "NotAvailable",
  2: "Assigned",
  3: "WaitingForRecycling",
  4: "Recycled",
};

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

  async getAssetById(id: string): Promise<Asset> {
    const response = await apiClient.get<any>(`/asset/${id}`);
    const data = response?.data?.data;
    if (!data) {
      throw new Error(response?.data?.message ?? "Cannot load asset detail.");
    }
    return {
      ...data,
      installedDate: format(new Date(data.installedDate), "dd/MM/yyyy"),
      state: STATE_REVERSE[data.state] ?? "Available",
    };
  },

  async updateAsset(id: string, values: EditAssetFormValues): Promise<void> {
    await apiClient.put(`/asset/${id}`, {
      name:          values.name.trim(),
      specification: values.specification.trim(),
      installedDate: values.installedDate!,
      state:         STATE_MAP[values.state],
    });
  },

  async deleteAsset(id: string): Promise<void> {
    await apiClient.delete(`/asset/${id}`);
  }
};
