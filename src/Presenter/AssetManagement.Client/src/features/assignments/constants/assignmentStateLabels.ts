import type { AssignmentState } from "../types/assignment.types";

export const ASSIGNMENT_STATE_OPTIONS = ["Accepted", "Waiting for Acceptance"] as const;

export const DEFAULT_ASSIGNMENT_STATES: string[] = [];

export const ASSIGNMENT_STATE_LABEL_TO_API: Record<string, AssignmentState> = {
  "Accepted": "Accepted",
  "Waiting for Acceptance": "WaitingForAcceptance",
};

const ASSIGNMENT_STATE_DISPLAY: Record<string, string> = {
  WaitingForAcceptance: "Waiting for Acceptance",
  Accepted: "Accepted",
  Declined: "Declined",
  WaitingForReturning: "Waiting for Returning",
  Returned: "Returned",
};

export function formatAssignmentState(state: AssignmentState): string {
  return ASSIGNMENT_STATE_DISPLAY[state] ?? state;
}
