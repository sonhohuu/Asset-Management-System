export type MyAssignmentListItem = {
  id: string;
  assetCode: string;
  assetName: string;
  category: string;
  assignedDate: string;
  state: number;
};

export type MyAssignmentQueryState = {
  sortBy: string | undefined;
  sortDir: "asc" | "desc" | undefined;
  page: number;
  pageSize: number;
};

export type GetMyAssignmentListParams = {
  page?: number;
  pageSize?: number;
  sortBy?: string;
  sortDir?: "asc" | "desc";
};
