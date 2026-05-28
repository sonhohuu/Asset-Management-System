import type { ApiResponse } from "@/shared/types/api.types"
import type { SignInRequest, SignInResponse } from "../types/auth.types";
import { useState } from "react";
import { authApi } from "../api/auth.api";
// import { setSessionStorage } from "@/stores/sessionStorageProvider";
interface UseLoginResult {
    mutate: (
        values: SignInRequest,
        callbacks?: {
            onSuccess?: (data: ApiResponse<SignInResponse>) => void;
            onError?: (error: Error) => void;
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
            onError?: (error: Error) => void;
        },
    ) {
        setIsPending(true);
        try {
            const data = await authApi.login(values);
            callbacks?.onSuccess?.(data);
        } catch (error) {
            callbacks?.onError?.(error as Error);
        } finally {
            setIsPending(false);
        }
    }

    return { mutate, isPending };

}