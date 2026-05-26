import type { UserRole } from "./routes";

export const fakeUser = {
  isAuthenticated: true,
  username: "binhnv",
  role: "admin" as UserRole,
};

export function hasRole(userRole: UserRole, allowedRoles?: UserRole[]) {
  if (!allowedRoles || allowedRoles.length === 0) {
    return true;
  }

  return allowedRoles.includes(userRole);
}
