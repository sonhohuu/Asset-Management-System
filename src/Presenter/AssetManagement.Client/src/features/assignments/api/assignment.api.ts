import { apiClient } from "@/api/client";
import type { ApiResponse } from "@/shared/types/api.types";
import type { PagedResult } from "@/shared/types/paged.types";

import type { CreateAssignmentFormValues } from "../schemas/assignment.schema";
import { toUtcDate } from "@/lib/utils";
import type { AssignmentDetail, AssignmentListItem, GetAssignmentListParams } from "../types/assignment.types";

// TODO: replace with real API call when GET /api/v1/assignments is implemented
const MOCK_ASSIGNMENTS: AssignmentListItem[] = [
  {
    id: "49ccebe1-eab8-4e0e-e8d1-08dec6a86759",
    assetCode: "LA000001",
    assetName: "Laptop Dell XPS 15",
    assignedTo: "annv",
    assignedBy: "annv",
    assignedDate: "2026-06-10",
    state: "WaitingForAcceptance",
  },
  {
    id: "00000000-0000-0000-0000-000000000002",
    assetCode: "MO100001",
    assetName: "Monitor Dell 24 inch",
    assignedTo: "anhnv2",
    assignedBy: "binhnv",
    assignedDate: "2024-01-15T00:00:00",
    state: "Accepted",
  },
  {
    id: "00000000-0000-0000-0000-000000000003",
    assetCode: "PC100002",
    assetName: "Personal Computer",
    assignedTo: "khoadt",
    assignedBy: "adminhn",
    assignedDate: "2024-03-20T00:00:00",
    state: "WaitingForAcceptance",
  },
  {
    id: "00000000-0000-0000-0000-000000000004",
    assetCode: "KB100005",
    assetName: "Keyboard Logitech MX Keys",
    assignedTo: "anhnth",
    assignedBy: "binhnv",
    assignedDate: "2023-05-08T00:00:00",
    state: "Accepted",
  },
  {
    id: "00000000-0000-0000-0000-000000000005",
    assetCode: "MS100007",
    assetName: "Mouse Logitech MX Master 3",
    assignedTo: "hungtv1",
    assignedBy: "adminhn",
    assignedDate: "2023-05-08T00:00:00",
    state: "Declined",
  },
  {
    id: "00000000-0000-0000-0000-000000000006",
    assetCode: "LA100010",
    assetName: "Laptop Dell XPS 15",
    assignedTo: "tuanla",
    assignedBy: "binhnv",
    assignedDate: "2022-11-01T00:00:00",
    state: "WaitingForReturning",
  },
  {
    id: "00000000-0000-0000-0000-000000000007",
    assetCode: "MO100004",
    assetName: "Monitor LG UltraWide 34",
    assignedTo: "anhnv2",
    assignedBy: "adminhn",
    assignedDate: "2025-02-20T00:00:00",
    state: "WaitingForAcceptance",
  },
  {
    id: "00000000-0000-0000-0000-000000000008",
    assetCode: "HD100002",
    assetName: "Headset Sony WH-1000XM5",
    assignedTo: "khoadt",
    assignedBy: "binhnv",
    assignedDate: "2021-07-30T00:00:00",
    state: "Returned",
  },
  {
    id: "00000000-0000-0000-0000-000000000009",
    assetCode: "PC100008",
    assetName: "Personal Computer HP EliteDesk",
    assignedTo: "tuanla",
    assignedBy: "adminhn",
    assignedDate: "2026-01-10T00:00:00",
    state: "Accepted",
  },
  {
    id: "00000000-0000-0000-0000-000000000010",
    assetCode: "LA100015",
    assetName: "Laptop Macbook Pro 14",
    assignedTo: "anhnth",
    assignedBy: "binhnv",
    assignedDate: "2026-04-05T00:00:00",
    state: "WaitingForAcceptance",
  },
];

export const assignmentApi = {
  // TODO: replace mock with: apiClient.get<{ data: Paginate<...> }>("/assignments", { params, paramsSerializer })
  async getAssignments(params: GetAssignmentListParams): Promise<PagedResult<AssignmentListItem>> {
    await new Promise((r) => setTimeout(r, 300));

    let items = [...MOCK_ASSIGNMENTS];

    if (params.search) {
      const q = params.search.toLowerCase();
      items = items.filter(
        (a) =>
          a.assetCode.toLowerCase().includes(q) ||
          a.assetName.toLowerCase().includes(q) ||
          a.assignedTo.toLowerCase().includes(q),
      );
    }

    if (params.states && params.states.length > 0) {
      items = items.filter((a) => params.states!.includes(a.state));
    }

    if (params.assignedDate) {
      items = items.filter((a) => a.assignedDate.startsWith(params.assignedDate!));
    }

    const sortBy = params.sortBy ?? "assignedDate";
    const desc = (params.sortDir ?? "desc") === "desc";
    const sortKey: keyof AssignmentListItem =
      sortBy === "assetCode" ? "assetCode"
      : sortBy === "assetName" ? "assetName"
      : sortBy === "assignedTo" ? "assignedTo"
      : sortBy === "assignedBy" ? "assignedBy"
      : sortBy === "state" ? "state"
      : "assignedDate";
    items.sort((a, b) => {
      const av = a[sortKey] as string;
      const bv = b[sortKey] as string;
      return desc ? bv.localeCompare(av) : av.localeCompare(bv);
    });

    const page = params.page ?? 1;
    const pageSize = params.pageSize ?? 5;
    const total = items.length;
    const totalPages = Math.max(1, Math.ceil(total / pageSize));
    const paged = items.slice((page - 1) * pageSize, page * pageSize);

    return { items: paged, page, pageSize, totalCount: total, totalPages };
  },

  async getAssignmentById(id: string): Promise<AssignmentDetail> {
    const response = await apiClient.get<ApiResponse<AssignmentDetail>>(`/assignments/${id}`);
    const data = response?.data?.data;
    if (!data) {
      throw new Error(response?.data?.message ?? "Cannot load assignment detail.");
    }
    return data;
  },

  async createAssignment(values: CreateAssignmentFormValues): Promise<object> {
    const { data: apiResponse } = await apiClient.post<ApiResponse<object>>("/assignments", {
      assetId: values.assetId.trim(),
      assignedToUserId: values.userId.trim(),
      assignedDate: toUtcDate(values.assignedDate),
      note: values.note.trim()
    });
    const result = apiResponse.data;
    console.log(apiResponse);
    return result;
  }
};
