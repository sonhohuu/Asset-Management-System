export interface SignInResponse {
    refreshToken: string,
    username: string,
    accessToken: string,
    location: number,
    role: number,
    hasChangedPasswordFirstTime: boolean
}

export interface SignInRequest {
    username: string,
    password: string
}

export interface ChangePasswordFirstTimeRequest {
    newPassword: string
}
