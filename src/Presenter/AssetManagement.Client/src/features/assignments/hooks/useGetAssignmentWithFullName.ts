import { useQuery } from "@tanstack/react-query";

import { assignmentApi } from "../api/assignment.api";

export function useGetAssignmentWithFullName(id: string) {
  return useQuery({
    queryKey: ["assignment-with-fullname", id],
    queryFn: () => assignmentApi.getAssignmentByIdWithFullName(id),
    enabled: !!id,
  });
}
