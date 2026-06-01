import { z } from "zod";

export const noSpecialChars = (fieldName: string) =>
  z
    .string()
    .min(1, `${fieldName} is required.`)
    .regex(
      /^[a-zA-Z\s\u00C0-\u024F\u1E00-\u1EFF]+$/,
      `${fieldName} must not contain numbers or special characters.`,
    );
