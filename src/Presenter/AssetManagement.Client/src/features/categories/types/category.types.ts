export interface CategoryResponse {
    id: string,
    name: string,
    prefix: string,
}

export interface CreateCategoryRequest {
    name: string,
    prefix: string
}