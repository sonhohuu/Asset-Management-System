import apiClient from "@/api/client";
import type { ApiResponse } from "@/shared/types/api.types";
import type { CategoryResponse, CreateCategoryRequest } from "../types/category.types";

export const categoryApi = {
    async getCategories(): Promise<ApiResponse<CategoryResponse[]>> {
        const { data } = await apiClient.get<ApiResponse<CategoryResponse[]>>("categories");
        return data;
    },
    async createCategory(request: CreateCategoryRequest): Promise<ApiResponse<string>> {
        const { data } = await apiClient.post<ApiResponse<string>>("categories", {
            name: request.name,
            prefix: request.prefix
        });
        return data;
    }

}