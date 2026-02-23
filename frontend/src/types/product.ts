export interface Product {
  id: number
  code: string
  createdAt: string
}

export interface CreateProductRequest {
  code: string
}
