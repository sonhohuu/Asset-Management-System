import { format } from "date-fns";

import { apiClient } from "@/api/client";
import type { PagedResult } from "@/shared/types/paged.types";
import type {
  CreateUserFormValues,
  EditUserFormValues,
  GetUsersRequest,
  User,
  UserRow,
} from "../types/user.types";

import type { UserListItem } from "../types/user";
import type { Paginate } from "../../../shared/types/paginate";

export const userApi = {
  async getUsers(request: GetUsersRequest): Promise<PagedResult<UserRow>> {
    const { data: apiResponse } = await apiClient.get<{
      data: Paginate<UserListItem>;
    }>("/user", {
      params: {
        page: request.page,
        pageSize: request.pageSize,
        search: request.search || undefined,
        type: request.type,
        sortBy: request.sortBy,
        sortDir: request.sortDir,
      },
    });

    const paginate = apiResponse.data;
    return {
      items: paginate.items as unknown as UserRow[],
      page: paginate.page,
      pageSize: paginate.size,
      totalCount: paginate.total,
      totalPages: paginate.totalPages,
    };
  },

  async getUserById(id: string): Promise<User> {
    const response = await apiClient.get<any>(`/user/${id}`);
    const data = response?.data?.data;

    if (!data) {
      throw new Error(response?.data?.message ?? "Cannot load user detail.");
    }

    const firstName = data.firstName ?? "";
    const lastName = data.lastName ?? "";

    return {
      ...data,
      firstName,
      lastName,
      fullName: `${firstName} ${lastName}`.trim(),
      gender: data.gender === 0 ? "Male" : "Female",
      type: data.type === 1 ? "Staff" : "Admin",
      location: data.location === 1 ? "HN" : "HCM",
    };
  },

  async getUserPage(id: string, request: Pick<GetUsersRequest, "sortBy" | "sortDir" | "pageSize">) {
    const { data: apiResponse } = await apiClient.get<{
      data: {
        userId: string;
        page: number;
        pageSize: number;
        totalCount: number;
        totalPages: number;
      };
    }>(`/user/page-of/${id}`, {
      params: {
        pageSize: request.pageSize,
        sortBy: request.sortBy,
        sortDir: request.sortDir,
      },
    });

    return apiResponse.data;
  },

  async createUser(values: CreateUserFormValues): Promise<User> {
    const { data } = await apiClient.post<User>("/user", {
      firstName: values.firstName.trim(),
      lastName: values.lastName.trim(),
      dateOfBirth: format(values.dateOfBirth!, "dd/MM/yyyy"),
      gender: values.gender === "Male" ? 0 : 1,
      joinedDate: format(values.joinedDate!, "dd/MM/yyyy"),
      type: values.type === "Admin" ? 0 : 1,
    });
    return data;
  },

  async updateUser(id: string, values: EditUserFormValues): Promise<User> {
    const { data } = await apiClient.put<User>(`/user/${id}`, {
      dateOfBirth: format(values.dateOfBirth!, "dd/MM/yyyy"),
      gender: values.gender === "Male" ? 0 : 1,
      joinedDate: format(values.joinedDate!, "dd/MM/yyyy"),
      type: values.type === "Admin" ? 0 : 1,
    });
    return data;
  },

  async deleteUser(id: string): Promise<void> {
    await apiClient.delete(`/user/${id}`);
  },
};
