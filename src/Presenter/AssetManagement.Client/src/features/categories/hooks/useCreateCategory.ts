import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { CreateCategoryRequest } from "../types/category.types";
import { categoryApi } from "../api/categories.api";
import type { ApiResponse } from "@/shared/types/api.types";
import axios, { AxiosError } from "axios";

export function useCreateCategory() {
    const queryClient = useQueryClient();
    return useMutation<ApiResponse<string>, AxiosError<ApiResponse<null>>, CreateCategoryRequest>({
        mutationFn: (values) => categoryApi.createCategory(values),
        onSuccess: () => {
            queryClient.invalidateQueries({
                queryKey: ["categories"]
            })
        },
        onError: (error) => {
            if (axios.isAxiosError(error)) {
                console.log("Status: ", error.response?.status);
                console.log("Body: ", error.response?.data);
            }
        }
    });
}