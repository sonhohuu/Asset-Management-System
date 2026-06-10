import { useMutation } from "@tanstack/react-query";
import { myAssignmentApi } from "../api/myAssignment.api";

type RespondPayload = { id: string; action: "Accept" | "Decline" };

export function useRespondAssignment() {
  return useMutation<void, Error, RespondPayload>({
    mutationFn: ({ id, action }) => myAssignmentApi.respondAssignment(id, action),
  });
}
