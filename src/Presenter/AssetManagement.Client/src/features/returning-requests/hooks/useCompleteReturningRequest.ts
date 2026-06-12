import { useMutation } from "@tanstack/react-query";
import { returningRequestApi } from "../api/returningRequest.api";

export function useCompleteReturningRequest() {
    return useMutation<void, Error, string>({
        mutationFn: (id: string) => returningRequestApi.completeRequest(id)
    })
}