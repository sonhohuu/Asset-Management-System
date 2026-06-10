export type AssignmentDetail = {
  id: string;
  assetCode: string;
  assetName: string;
  specification: string;
  assignedTo: string;
  assignedBy: string;
  assignedDate: string;
  state: number;
  note: string | null;
};

export type AssignmentState =
  | "WaitingForAcceptance"
  | "Accepted"
  | "Declined"
  | "WaitingForReturning"
  | "Returned";

export interface AssignmentListItem {
  id: string;
  assetCode: string;
  assetName: string;
  assignedTo: string;
  assignedBy: string;
  assignedDate: string;
  state: AssignmentState;
}

export interface AssignmentQueryState {
  search: string;
  states: string[];
  assignedDate: Date | undefined;
  sortBy: string | undefined;
  sortDir: "asc" | "desc" | undefined;
  page: number;
  pageSize: number;
}

export interface GetAssignmentListParams {
  page?: number;
  pageSize?: number;
  search?: string;
  states?: AssignmentState[];
  assignedDate?: string;
  sortBy?: string;
  sortDir?: "asc" | "desc";
}

export interface CreateAssignmentRequest {
  assetId: string,
  assignedToUserId: string,
  assignedDate: Date,
  note: string
}
