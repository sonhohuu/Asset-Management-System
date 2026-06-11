import { useMutation, useQueryClient } from "@tanstack/react-query";

import { toUtcDate } from "@/lib/utils";

import { assignmentApi } from "../api/assignment.api";
import type { EditAssignmentFormValues } from "../schemas/assignment.schema";

export function useEditAssignment() {
  const queryClient = useQueryClient();

  return useMutation<void, Error, { id: string; values: EditAssignmentFormValues }>({
    mutationFn: ({ id, values }) =>
      assignmentApi.updateAssignment(id, {
        assetId: values.assetId,
        assignedToUserId: values.userId,
        assignedDate: toUtcDate(values.assignedDate).toISOString(),
        note: values.note.trim(),
      }),
    onSuccess: (_, { id }) => {
      queryClient.invalidateQueries({ queryKey: ["assignment", id] });
      queryClient.invalidateQueries({ queryKey: ["assignment-with-fullname", id] });
      queryClient.invalidateQueries({ queryKey: ["assignments"] });
    },
  });
}
