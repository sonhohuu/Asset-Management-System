import { apiClient } from "@/api/client";
import type { ApiResponse } from "@/shared/types/api.types";
import type { PagedResult } from "@/shared/types/paged.types";
import type { Paginate } from "@/shared/types/paginate";

import type { CreateAssignmentFormValues } from "../schemas/assignment.schema";
import { toUtcDate } from "@/lib/utils";
import type {
  AssignmentDetail,
  AssignmentDetailWithUserFullName,
  AssignmentListItem,
  AssignmentState,
  GetAssignmentListParams,
  UpdateAssignmentRequest,
} from "../types/assignment.types";

const STATE_MAP: Record<AssignmentState, number> = {
  WaitingForAcceptance: 0,
  Accepted: 1,
  Declined: 2,
  WaitingForReturning: 3,
  Returned: 4,
};

const STATE_REVERSE: Record<number, AssignmentState> = {
  0: "WaitingForAcceptance",
  1: "Accepted",
  2: "Declined",
  3: "WaitingForReturning",
  4: "Returned",
};

type AssignmentListApiItem = Omit<AssignmentListItem, "state"> & {
  state: number;
};

export const assignmentApi = {
  async getAssignments(
    params: GetAssignmentListParams,
  ): Promise<PagedResult<AssignmentListItem>> {
    const { data: apiResponse } = await apiClient.get<
      ApiResponse<Paginate<AssignmentListApiItem>>
    >("/assignments", {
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
                ? [`${encodeURIComponent(key)}=${encodeURIComponent(value)}`]
                : [],
          )
          .join("&"),
    });

    const page = apiResponse.data;
    return {
      items: page.items.map((item) => ({
        ...item,
        state: STATE_REVERSE[item.state] ?? String(item.state),
      })),
      page: page.page,
      pageSize: page.size,
      totalCount: page.total,
      totalPages: page.totalPages,
    };
  },

  async getAssignmentById(id: string): Promise<AssignmentDetail> {
    const response = await apiClient.get<ApiResponse<AssignmentDetail>>(
      `/assignments/${id}`,
    );
    const data = response?.data?.data;
    if (!data) {
      throw new Error(
        response?.data?.message ?? "Cannot load assignment detail.",
      );
    }
    return data;
  },

  async getAssignmentByIdWithFullName(
    id: string,
  ): Promise<AssignmentDetailWithUserFullName> {
    const response = await apiClient.get<
      ApiResponse<AssignmentDetailWithUserFullName>
    >(`/assignments/with-fullname/${id}`);
    const data = response?.data?.data;
    if (!data) {
      throw new Error(
        response?.data?.message ?? "Cannot load assignment detail.",
      );
    }
    return data;
  },

  async createAssignment(values: CreateAssignmentFormValues): Promise<object> {
    const { data: apiResponse } = await apiClient.post<ApiResponse<object>>(
      "/assignments",
      {
        assetId: values.assetId.trim(),
        assignedToUserId: values.userId.trim(),
        assignedDate: toUtcDate(values.assignedDate),
        note: values.note.trim(),
      },
    );
    const result = apiResponse.data;
    console.log(apiResponse);
    return result;
  },

  async updateAssignment(
    id: string,
    values: UpdateAssignmentRequest,
  ): Promise<void> {
    await apiClient.put(`/assignments/${id}`, values);
  },

  async deleteAssignment(assignmentId: string): Promise<void> {
    // TODO: Call the delete assignment API when the endpoint is available.
    console.warn(
      "deleteAssignment is not implemented yet. Assignment ID:",
      assignmentId,
    );
    void assignmentId;
  },
};
