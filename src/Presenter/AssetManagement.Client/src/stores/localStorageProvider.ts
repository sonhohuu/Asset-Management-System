// =========================
// LOCAL STORAGE FUNCTIONS
// =========================

/**
    * Set localStorage item
    */
export function setLocalStorage<T>(key: string, value: T): void {
    if (typeof value === "string") localStorage.setItem(key, value); 
    else localStorage.setItem(key, JSON.stringify(value));
}

/**
    * Get sessionStorage item
    */
export function getLocalStorage<T>(key: string): T | null {
    const value = localStorage.getItem(key);

    if (!value) return null;

    try {
        return JSON.parse(value) as T;
    } catch {
        return value as T;
    }
}

/**
    * Remove sessionStorage item
    */
export function removeLocalStorage(key: string): void {
    localStorage.removeItem(key);
}

/**
 * Clear sessionStorage
 */
export function clearLocalStorage(): void {
    localStorage.clear();
}

/**
 * Check sessionStorage item exists
 */
export function hasLocalStorage(key: string): boolean {
    return localStorage.getItem(key) !== null;
}
