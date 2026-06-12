import type { ReturningRequestState } from "../types/returningRequest.types";

export const RETURNING_REQUEST_STATE_OPTIONS = [
  "Waiting for returning",
  "Completed",
] as const;

export const DEFAULT_RETURNING_REQUEST_STATES: string[] = [
  ...RETURNING_REQUEST_STATE_OPTIONS,
];

export const RETURNING_REQUEST_STATE_LABEL_TO_API: Record<
  string,
  ReturningRequestState
> = {
  "Waiting for returning": "WaitingForReturning",
  Completed: "Completed",
};

const STATE_DISPLAY: Record<ReturningRequestState, string> = {
  WaitingForReturning: "Waiting for returning",
  Completed: "Completed",
  Cancelled: "Cancelled",
};

export function formatReturningRequestState(
  state: ReturningRequestState,
): string {
  return STATE_DISPLAY[state] ?? state;
}
