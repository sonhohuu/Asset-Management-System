import { useMutation } from "@tanstack/react-query";

import { returningRequestApi } from "../api/returningRequest.api";

export function useCancelReturningRequest() {
  return useMutation<void, Error, string>({
    mutationFn: (returningRequestId) =>
      returningRequestApi.cancelReturningRequest(returningRequestId),
  });
}
