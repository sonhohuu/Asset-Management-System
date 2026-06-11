export function parseAssignmentUtcDate(value: string): Date {
  const normalized = value.includes("T") ? value : value.replace(" ", "T");
  const hasTimezone = /(?:Z|[+-]\d{2}:\d{2})$/i.test(normalized);

  return new Date(hasTimezone ? normalized : `${normalized}Z`);
}

