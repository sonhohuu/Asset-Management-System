import { apiClient } from "@/api/client";
import type { ApiResponse } from "@/shared/types/api.types";
import type { Paginate } from "@/shared/types/paginate";
import type { PagedResult } from "@/shared/types/paged.types";
import type { AssignmentDetail } from "@/features/assignments/types/assignment.types";
import type { GetMyAssignmentListParams, MyAssignmentListItem } from "../types/myAssignment.types";

export const myAssignmentApi = {
  async getMyAssignments(
    params: GetMyAssignmentListParams,
  ): Promise<PagedResult<MyAssignmentListItem>> {
    const { data: apiResponse } = await apiClient.get<
      ApiResponse<Paginate<MyAssignmentListItem>>
    >("/my-assignment", { params });
    const p = apiResponse.data;
    return {
      items: p.items,
      page: p.page,
      pageSize: p.size,
      totalCount: p.total,
      totalPages: p.totalPages,
    };
  },

  async getMyAssignmentById(id: string): Promise<AssignmentDetail> {
    const response = await apiClient.get<ApiResponse<AssignmentDetail>>(
      `/my-assignment/${id}`,
    );
    const data = response?.data?.data;
    if (!data) {
      throw new Error(response?.data?.message ?? "Cannot load assignment detail.");
    }
    return data;
  },

  async respondAssignment(id: string, action: "Accept" | "Decline"): Promise<void> {
    const ACTION_VALUE = { Accept: 0, Decline: 1 } as const;
    await apiClient.post(`/my-assignment/${id}/respond`, { action: ACTION_VALUE[action] });
  },
};
