import type { ApiResponse } from "@/shared/types/api.types"
import type { SignInRequest, SignInResponse } from "../types/auth.types";
import { useState } from "react";
import { authApi } from "../api/auth.api";
import axios, { AxiosError } from "axios";
// import { setSessionStorage } from "@/stores/sessionStorageProvider";
interface UseLoginResult {
    mutate: (
        values: SignInRequest,
        callbacks?: {
            onSuccess?: (data: ApiResponse<SignInResponse>) => void;
            onError?: (error: AxiosError) => void;
        },
    ) => Promise<void>;
    isPending: boolean;
}

export function useLogin(): UseLoginResult {
    const [isPending, setIsPending] = useState(false);
    async function mutate(
        values: SignInRequest,
        callbacks?: {
            onSuccess?: (data: ApiResponse<SignInResponse>) => void;
            onError?: (error: AxiosError<ApiResponse<null>>) => void;
        },
    ) {
        setIsPending(true);
        try {
            const data = await authApi.login(values);
            callbacks?.onSuccess?.(data);
        } catch (error) {
            if (axios.isAxiosError(error)) {
                console.log("Status:", error.response?.status);
                console.log("Body:", error.response?.data);
                callbacks?.onError?.(error as AxiosError<ApiResponse<null>>);
            }
        } finally {
            setIsPending(false);
        }
    }

    return { mutate, isPending };

}