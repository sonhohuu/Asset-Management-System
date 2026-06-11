import { format } from "date-fns";

import type { AssignmentDetail } from "../types/assignment.types";
import { parseAssignmentUtcDate } from "../utils/assignmentDate";

const STATE_DISPLAY: Record<number, string> = {
  0: "Waiting for Acceptance",
  1: "Accepted",
  2: "Declined",
  3: "Waiting for Returning",
  4: "Returned",
};

export type AssignmentDetailField = {
  label: string;
  key: keyof AssignmentDetail;
  testId: string;
  render?: (value: AssignmentDetail[keyof AssignmentDetail]) => string;
};

export const assignmentDetailFields: AssignmentDetailField[] = [
  { label: "Asset Code",    key: "assetCode",     testId: "assetCode" },
  { label: "Asset Name",    key: "assetName",     testId: "assetName" },
  { label: "Specification", key: "specification", testId: "specification" },
  { label: "Assigned to",   key: "assignedTo",    testId: "assignedTo" },
  { label: "Assigned by",   key: "assignedBy",    testId: "assignedBy" },
  {
    label: "Assigned Date",
    key: "assignedDate",
    testId: "assignedDate",
    render: (v) => format(parseAssignmentUtcDate(String(v)), "dd/MM/yyyy"),
  },
  {
    label: "State",
    key: "state",
    testId: "state",
    render: (v) => STATE_DISPLAY[Number(v)] ?? String(v),
  },
  {
    label: "Note",
    key: "note",
    testId: "assignedNote",
    render: (v) => (v != null && String(v) !== "" ? String(v) : "—"),
  },
];
