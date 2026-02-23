import axios from 'axios'
import type { Product, CreateProductRequest } from '@/types/product'

const BASE_URL = import.meta.env.VITE_API_BASE_URL

export async function getAll(): Promise<Product[]> {
  const response = await axios.get<{ id: number; productCode: string; createdAt: string }[]>(BASE_URL)
  return response.data.map((p) => ({ id: p.id, code: p.productCode, createdAt: p.createdAt }))
}

export async function create(request: CreateProductRequest): Promise<Product> {
  const response = await axios.post<{ id: number; productCode: string; createdAt: string }>(
    BASE_URL,
    { productCode: request.code },
  )
  return { id: response.data.id, code: response.data.productCode, createdAt: response.data.createdAt }
}

export async function remove(id: number): Promise<void> {
  await axios.delete(`${BASE_URL}/${id}`)
}
