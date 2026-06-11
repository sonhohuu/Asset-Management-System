import { useMutation } from "@tanstack/react-query";

import { assignmentApi } from "../api/assignment.api";

export function useDeleteAssignment() {
  return useMutation<void, Error, string>({
    mutationFn: (id: string) => assignmentApi.deleteAssignment(id),
  });
}
