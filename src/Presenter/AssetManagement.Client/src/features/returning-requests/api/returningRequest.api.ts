import { apiClient } from "@/api/client";
import type { ApiResponse } from "@/shared/types/api.types";
import type { PagedResult } from "@/shared/types/paged.types";
import type { Paginate } from "@/shared/types/paginate";

import type {
  GetReturningRequestListParams,
  ReturningRequestListItem,
  ReturningRequestState,
} from "../types/returningRequest.types";

const STATE_MAP: Record<ReturningRequestState, number> = {
  WaitingForReturning: 0,
  Completed: 1,
  Cancelled: 2,
};

const STATE_REVERSE: Record<number, ReturningRequestState> = {
  0: "WaitingForReturning",
  1: "Completed",
  2: "Cancelled",
};

type ReturningRequestListApiItem = Omit<
  ReturningRequestListItem,
  "state"
> & {
  state: number;
};

export const returningRequestApi = {
  async getReturningRequests(
    params: GetReturningRequestListParams,
  ): Promise<PagedResult<ReturningRequestListItem>> {
    const { data: apiResponse } = await apiClient.get<
      ApiResponse<Paginate<ReturningRequestListApiItem>>
    >("/returning-requests", {
      params: {
        ...params,
        states: params.states?.map((state) => STATE_MAP[state]),
      },
      paramsSerializer: (queryParams) =>
        Object.entries(queryParams)
          .flatMap(([key, value]) =>
            Array.isArray(value)
              ? value.map(
                  (item) =>
                    `${encodeURIComponent(key)}=${encodeURIComponent(item)}`,
                )
              : value != null
                ? [
                    `${encodeURIComponent(key)}=${encodeURIComponent(value)}`,
                  ]
                : [],
          )
          .join("&"),
    });

    const page = apiResponse.data;
    return {
      items: page.items.map((item) => ({
        ...item,
        state: STATE_REVERSE[item.state] ?? "WaitingForReturning",
      })),
      page: page.page,
      pageSize: page.size,
      totalCount: page.total,
      totalPages: page.totalPages,
    };
  },

  async createReturningRequest(assignmentId: string): Promise<void> {
    await apiClient.post(`/returning-requests/${assignmentId}`);
  },

  async cancelReturningRequest(returningRequestId: string): Promise<void> {
    await apiClient.post(`/returning-requests/${returningRequestId}/cancel`);
  },

  async completeRequest(id: string): Promise<void> {
    await apiClient.put(`/returning-requests/complete/${id}`);
  }
};
