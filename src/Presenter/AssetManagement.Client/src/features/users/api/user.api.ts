import type { PagedResult } from "@/shared/types/paged.types";
import type { GetUsersRequest, UserRow } from "../types/user.types";
import { usersMock } from "../data/users.mock";

function parseDate(date: string) {
  const [day, month, year] = date.split("/").map(Number);
  return new Date(year, month - 1, day).getTime();
}

function getSortValue(user: UserRow, sortBy: GetUsersRequest["sortBy"]) {
  if (!sortBy) return "";

  if (sortBy === "joinedDate") {
    return parseDate(user.joinedDate);
  }

  return String(user[sortBy]).toLowerCase();
}

export const userApi = {
  async getUsers(request: GetUsersRequest): Promise<PagedResult<UserRow>> {
    let result = [...usersMock];

    if (request.search?.trim()) {
      const keyword = request.search.trim().toLowerCase();

      result = result.filter(
        (user) =>
          user.fullName.toLowerCase().includes(keyword) ||
          user.staffCode.toLowerCase().includes(keyword),
      );
    }

    if (request.type) {
      result = result.filter((user) => user.type === request.type);
    }

    if (request.sortBy && request.sortDir) {
      result.sort((first, second) => {
        const firstValue = getSortValue(first, request.sortBy);
        const secondValue = getSortValue(second, request.sortBy);

        if (firstValue < secondValue) {
          return request.sortDir === "asc" ? -1 : 1;
        }

        if (firstValue > secondValue) {
          return request.sortDir === "asc" ? 1 : -1;
        }

        return 0;
      });
    }

    const totalCount = result.length;
    const totalPages = Math.ceil(totalCount / request.pageSize);
    const startIndex = (request.page - 1) * request.pageSize;

    return {
      items: result.slice(startIndex, startIndex + request.pageSize),
      page: request.page,
      pageSize: request.pageSize,
      totalCount,
      totalPages,
    };
  },
};
