import { z } from "zod";
import { noSpecialChars } from "@/helpers/noSpecialChars";

function superRefineDate(
  data: { dateOfBirth?: Date; joinedDate?: Date },
  ctx: z.RefinementCtx,
) {
  if (data.dateOfBirth) {
    const today = new Date();
    const ageFromToday =
      (today.getTime() - data.dateOfBirth.getTime()) /
      (1000 * 60 * 60 * 24 * 365.25);

    if (ageFromToday < 18) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["dateOfBirth"],
        message: "User is under 18. Please select a different date.",
      });
    }
  }

  if (data.joinedDate) {
    const day = data.joinedDate.getDay();
    if (day === 0 || day === 6) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["joinedDate"],
        message:
          "Joined date is Saturday or Sunday. Please select a different date.",
      });
    }

    if (!data.dateOfBirth) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["joinedDate"],
        message: "Please select Date of Birth.",
      });
    } else {
      const eighteenthBirthday = new Date(data.dateOfBirth);
      eighteenthBirthday.setFullYear(eighteenthBirthday.getFullYear() + 18);

      if (data.joinedDate < eighteenthBirthday) {
        ctx.addIssue({
          code: z.ZodIssueCode.custom,
          path: ["joinedDate"],
          message:
            "User under the age of 18 may not join company. Please select a different date.",
        });
      }
    }
  }
}

export const createUserSchema = z
  .object({
    firstName: noSpecialChars("First name"),
    lastName: noSpecialChars("Last name"),
    dateOfBirth: z.preprocess(
      (val) => val,
      z.date({ message: "Date of birth is required." }),
    ),
    gender: z.enum(["Male", "Female"]),
    joinedDate: z.preprocess(
      (val) => val,
      z.date({ message: "Joined date is required." }),
    ),
    type: z.string().min(1, "Type is required."),
  })
  .superRefine(superRefineDate);

export const editUserSchema = z
  .object({
    dateOfBirth: z.preprocess(
      (val) => val,
      z.date({ message: "Date of birth is required." }),
    ),
    gender: z.enum(["Male", "Female"]),
    joinedDate: z.preprocess(
      (val) => val,
      z.date({ message: "Joined date is required." }),
    ),
    type: z.string().min(1, "Type is required."),
  })
  .superRefine(superRefineDate);

export type CreateUserFormValues = z.infer<typeof createUserSchema>;
export type EditUserFormValues = z.infer<typeof editUserSchema>;