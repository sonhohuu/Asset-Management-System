import { useQuery } from "@tanstack/react-query";

import { assignmentApi } from "../api/assignment.api";

export function useGetAssignment(id: string) {
  return useQuery({
    queryKey: ["assignment", id],
    queryFn: () => assignmentApi.getAssignmentById(id),
    enabled: !!id,
  });
}
