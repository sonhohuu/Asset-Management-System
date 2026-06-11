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

export type UserSortBy =
  | "staffCode"
  | "fullName"
  | "joinedDate"
  | "type"
  | "createdDate";

export type SortDir = "asc" | "desc";

export type GetUsersRequest = {
  search?: string;
  type?: UserRole;
  sortBy?: UserSortBy;
  sortDir?: SortDir;
  page: number;
  pageSize: number;
};

export type Gender = "Male" | "Female";
export type UserType = "Admin" | "Staff";

export interface CreateUserFormValues {
  firstName: string;
  lastName: string;
  dateOfBirth: Date | undefined;
  gender: Gender;
  joinedDate: Date | undefined;
  type: string;
}

export interface CreateUserPayload {
  firstName: string;
  lastName: string;
  dateOfBirth: Date;
  gender: number;
  joinedDate: Date;
  type: number;
}

export interface EditUserPayload {
  dateOfBirth: string;
  gender: Gender;
  joinedDate: string;
  type: UserType;
}

export interface EditUserFormValues {
  dateOfBirth: Date | undefined;
  gender: Gender;
  joinedDate: Date | undefined;
  type: string;
}

export type UserQueryState = {
  search: string;
  types: UserRole[];
  sortBy?: GetUsersRequest["sortBy"];
  sortOrder?: GetUsersRequest["sortDir"];
  page: number;
  pageSize: number;
};

export interface User {
  id: string;
  staffCode: string;
  firstName: string;
  lastName: string;
  fullName: string;
  username: string;
  dateOfBirth: string;
  gender: Gender;
  joinedDate: string;
  type: UserType;
  location: string;
}
