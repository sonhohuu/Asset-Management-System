import type { AuthUser } from "@/contexts/AuthContext";
import { getSessionStorage } from "@/stores/sessionStorageProvider";

export function restoreAuthFromSession(): { user: AuthUser | null; accessToken: string | null } {
    const accessToken = getSessionStorage<string>("accessToken");
    const role = getSessionStorage<string>("role") as AuthUser["role"] | null;
    const location = getSessionStorage<string>("location") as AuthUser["location"] | null;
    const username = getSessionStorage<string>("username") as AuthUser["username"] | null;
    const hasChangedPasswordFirstTime = getSessionStorage<boolean>("hasChangedPasswordFirstTime");

    if (accessToken && role && location && username && hasChangedPasswordFirstTime !== null) {
    return {
            accessToken,
            user: { role, location, hasChangedPasswordFirstTime, username },
        };
    }

    return { user: null, accessToken: null };
}