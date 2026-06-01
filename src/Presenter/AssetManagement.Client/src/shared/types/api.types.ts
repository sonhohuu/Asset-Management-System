export type ApiResponse<T> = {
    success: boolean,
    data: T,
    message: string,
    errorCode: string | null,
    validationErrors: string[] | null,
    details: string | null,
    timestamp: string | null
}

export class ApiError extends Error {
    status: number;
    response?: unknown;

    constructor(
        status: number,
        response?: unknown,
        message?: string,
    ) {
        super(message);

        this.status = status;
        this.response = response;

        this.name = "ApiError";
    }
}