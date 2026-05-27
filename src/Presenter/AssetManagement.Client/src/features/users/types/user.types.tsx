export type Gender = "Male" | "Female";
export type UserType = "Admin" | "Staff";
 
export interface CreateUserFormValues {
  firstName: string;
  lastName: string;
  dateOfBirth: Date | undefined;
  gender: Gender;
  joinedDate: Date | undefined;
  type: string;
}
 
export interface CreateUserPayload {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: number;
  joinedDate: string;
  type: number;
}

export interface EditUserPayload {
  dateOfBirth: string;
  gender: Gender;
  joinedDate: string;
  type: UserType;
}

export interface EditUserFormValues {
  dateOfBirth: Date | undefined;
  gender: Gender;
  joinedDate: Date | undefined;
  type: string;
}
 
export interface User {
  id: string;
  staffCode: string;
  firstName: string;
  lastName: string;
  fullName: string;
  username: string;
  dateOfBirth: string;
  gender: Gender;
  joinedDate: string;
  type: UserType;
  location: string;
}