import { format } from "date-fns";
 
import { apiClient } from "@/api/client";
 
import type { CreateUserFormValues, CreateUserPayload, EditUserFormValues, EditUserPayload, User } from "../types/user.types";
 
function toCreatePayload(values: CreateUserFormValues): CreateUserPayload {
  return {
    firstName: values.firstName.trim(),
    lastName: values.lastName.trim(),
    dateOfBirth: format(values.dateOfBirth!, "dd/MM/yyyy"),
    gender: values.gender === "Male" ? 0 : 1,
    joinedDate: format(values.joinedDate!, "dd/MM/yyyy"),
    type: values.type === "Admin" ? 0 : 1,
  };
}

function toEditPayload(values: EditUserFormValues): EditUserPayload {
  return {
    dateOfBirth: format(values.dateOfBirth!, "yyyy-MM-dd"),
    gender: values.gender,
    joinedDate: format(values.joinedDate!, "yyyy-MM-dd"),
    type: values.type as EditUserPayload["type"],
  };
}

export async function createUser(values: CreateUserFormValues): Promise<User> {
  const { data } = await apiClient.post<User>("/user", toCreatePayload(values));
  return data;
}
 
export async function getUsers(): Promise<User[]> {
  const { data } = await apiClient.get<User[]>("/users");
  return data;
}

export async function getUserById(id: string): Promise<User> {
  const { data } = await apiClient.get<User>(`/users/${id}`);
  return data;
}

export async function updateUser(id: string, values: EditUserFormValues): Promise<User> {
  const { data } = await apiClient.put<User>(`/users/${id}`, toEditPayload(values));
  return data;
}

export async function deleteUser(id: string): Promise<void> {
  await apiClient.delete(`/user/${id}`);
}