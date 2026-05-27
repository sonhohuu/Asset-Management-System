export type UserRole = "Admin" | "Staff";

export type UserRow = {
  id: string;
  staffCode: string;
  fullName: string;
  username: string;
  joinedDate: string;
  type: UserRole;
  isDisabled: boolean;
  hasValidAssignments: boolean;
};

export type UserSortBy = "staffCode" | "fullName" | "joinedDate" | "type";

export type SortDir = "asc" | "desc";

export type GetUsersRequest = {
  search?: string;
  type?: UserRole;
  sortBy?: UserSortBy;
  sortDir?: SortDir;
  page: number;
  pageSize: number;
};
