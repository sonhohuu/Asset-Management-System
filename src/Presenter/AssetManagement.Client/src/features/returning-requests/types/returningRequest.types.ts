export type ReturningRequestState =
  | "WaitingForReturning"
  | "Completed"
  | "Cancelled";

export interface ReturningRequestListItem {
  id: string;
  assignmentId: string;
  assetCode: string;
  assetName: string;
  requestedBy: string;
  assignedDate: string;
  acceptedBy: string | null;
  returnedDate: string | null;
  state: ReturningRequestState;
}

export interface ReturningRequestQueryState {
  search: string;
  states: string[];
  returnedDate: Date | undefined;
  sortBy: string;
  sortDir: "asc" | "desc";
  page: number;
  pageSize: number;
}

export interface GetReturningRequestListParams {
  page?: number;
  pageSize?: number;
  search?: string;
  states?: ReturningRequestState[];
  returnedDate?: string;
  sortBy?: string;
  sortDir?: "asc" | "desc";
}
