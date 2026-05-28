export type ApiResponse<T> = {
    success: boolean,
    data: T,
    message: string,
    errorCode: string | null,
    validationErrors: string[] | null,
    details: string | null,
    timestamp: string | null
}