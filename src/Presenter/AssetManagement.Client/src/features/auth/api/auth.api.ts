// import { ApiError } from './../../../shared/types/api.types';
import { apiClient } from "@/api/client";
import type {ChangePasswordFirstTimeRequest, SignInRequest, SignInResponse } from "../types/auth.types";
import type { ApiResponse } from "@/shared/types/api.types";
// import axios from "axios";

export const authApi = {
    async login(request: SignInRequest): Promise<ApiResponse<SignInResponse>> {
        const { data } = await apiClient.post<ApiResponse<SignInResponse>>("/auth/login", {
            username: request.username,
            password: request.password
        });
        return data;
    },

    async changePasswordFirstTime(request: ChangePasswordFirstTimeRequest): Promise<boolean> {
        await apiClient.post("auth/change-password-first-time", {
            newPassword: request.newPassword
        });
        return true;
    },

    async refreshToken(): Promise<ApiResponse<SignInResponse>> {
        const { data } = await apiClient.post<ApiResponse<SignInResponse>>(
            "/auth/refresh-token"
        );
        return data;
    },

    async logout(): Promise<void> {
        await apiClient.post("auth/logout");
    }
}