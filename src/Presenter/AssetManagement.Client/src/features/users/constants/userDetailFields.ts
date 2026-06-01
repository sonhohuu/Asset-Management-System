import type { DetailField } from "@/shared/components/DetailDialog";
import type { User } from "../types/user.types";

export const userDetailFields: DetailField<User>[] = [
  { label: "Staff Code", key: "staffCode" },
  { label: "Full Name", key: "fullName" },
  { label: "Username", key: "username" },
  { label: "Date of Birth", key: "dateOfBirth" },
  { label: "Gender", key: "gender" },
  { label: "Joined Date", key: "joinedDate" },
  { label: "Type", key: "type" },
  { label: "Location", key: "location" },
];
