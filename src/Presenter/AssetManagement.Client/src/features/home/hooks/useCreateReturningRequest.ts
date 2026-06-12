import { useMutation } from "@tanstack/react-query";

import { returningRequestApi } from "@/features/returning-requests/api/returningRequest.api";

export function useCreateReturningRequest() {
  return useMutation<void, Error, string>({
    mutationFn: (assignmentId) =>
      returningRequestApi.createReturningRequest(assignmentId),
  });
}
