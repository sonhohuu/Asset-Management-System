import { apiClient } from "@/api/client";
import type { GetAssetListParams, AssetListItem, HistoricalAssignment, AssetHistoryQueryState } from "../types/asset.types";
import type { PagedResult } from "@/shared/types/paged.types";
import type { Paginate } from "@/shared/types/paginate";
import type { ApiResponse } from "@/shared/types/api.types";

import { format } from "date-fns";
import type { Asset, EditAssetRequest } from "../types/asset.types";
import type { CreateAssetFormValues } from "../schemas/asset.schema";

const STATE_MAP: Record<string, number> = {
  Available: 0,
  NotAvailable: 1,
  Assigned: 2,
  WaitingForRecycling: 3,
  Recycled: 4,
};

const STATE_REVERSE: Record<number, string> = {
  0: "Available",
  1: "NotAvailable",
  2: "Assigned",
  3: "WaitingForRecycling",
  4: "Recycled",
};

export const assetApi = {
  async getAssets(
    params: GetAssetListParams,
  ): Promise<PagedResult<AssetListItem>> {
    const { data: apiResponse } = await apiClient.get<{
      data: Paginate<{
        id: string;
        assetCode: string;
        assetName: string;
        categoryName: string;
        state: number;
        location?: string;
      }>;
    }>("/asset", {
      params: {
        ...params,
        states: params.states
          ?.map((s) => STATE_MAP[s])
          .filter((n) => n !== undefined),
      },
      paramsSerializer: (p) =>
        Object.entries(p)
          .flatMap(([k, v]) =>
            Array.isArray(v)
              ? v.map(
                  (item) =>
                    `${encodeURIComponent(k)}=${encodeURIComponent(item)}`,
                )
              : v != null
                ? [`${encodeURIComponent(k)}=${encodeURIComponent(v)}`]
                : [],
          )
          .join("&"),
    });
    const p = apiResponse.data;
    return {
      items: p.items.map((item) => ({
        id: item.id,
        assetCode: item.assetCode,
        assetName: item.assetName,
        category: item.categoryName,
        state: STATE_REVERSE[item.state] ?? String(item.state),
        location: item.location ?? "",
      })),
      page: p.page,
      pageSize: p.size,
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

  async getAssetHistory(
    params: AssetHistoryQueryState,
  ): Promise<PagedResult<HistoricalAssignment>> {
    const { data: apiResponse } = await apiClient.get<{
      data: Paginate<{
        id: string;
        assignedDate: Date;
        assignedTo: string;
        assignedBy: string;
        returnedDate: Date | null;
      }>;
    }>(`/asset/history`, {
      params: {
        page: params.page,
        pageSize: params.pageSize,
        assetId: params.assetId,
      },
    });

    const p = apiResponse.data;
    return {
      items: p.items.map((item) => ({
        id: item.id,
        assignedDate: item.assignedDate,
        assignedTo: item.assignedTo,
        assignedBy: item.assignedBy,
        returnedDate: item.returnedDate ?? null,
      })),
      page: p.page,
      pageSize: p.size,
      totalCount: p.total,
      totalPages: p.totalPages,
    };
  },

  async createAsset(values: CreateAssetFormValues): Promise<AssetListItem> {
    const { data: apiResponse } = await apiClient.post<
      ApiResponse<{
        id: string;
        assetCode: string;
        assetName: string;
        categoryName: string;
        state: number;
        location: string;
      }>
    >("/asset", {
      assetName: values.name.trim(),
      categoryId: values.categoryId,
      specification: values.specification.trim(),
      installedDate: values.installedDate,
      state: STATE_MAP[values.state],
    });
    const d = apiResponse.data;
    return {
      id: d.id,
      assetCode: d.assetCode,
      assetName: d.assetName,
      category: d.categoryName,
      state: STATE_REVERSE[d.state] ?? "Available",
      location: d.location,
    };
  },

  async updateAsset(id: string, values: EditAssetRequest): Promise<void> {
    await apiClient.put(`/asset/${id}`, {
      name: values.name.trim(),
      specification: values.specification.trim(),
      installedDate: values.installedDate,
      state: STATE_MAP[values.state],
    });
  },

  async deleteAsset(id: string): Promise<void> {
    await apiClient.delete(`/asset/${id}`);
  },
};
