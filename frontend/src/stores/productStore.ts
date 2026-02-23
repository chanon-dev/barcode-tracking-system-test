import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Product } from '@/types/product'
import * as productService from '@/services/productService'

export const useProductStore = defineStore('product', () => {
  const products = ref<Product[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchAll() {
    loading.value = true
    error.value = null
    try {
      products.value = await productService.getAll()
    } catch {
      error.value = 'Failed to fetch products'
    } finally {
      loading.value = false
    }
  }

  async function add(code: string): Promise<void> {
    const product = await productService.create({ code })
    products.value.push(product)
  }

  async function remove(id: number): Promise<void> {
    await productService.remove(id)
    products.value = products.value.filter((p) => p.id !== id)
  }

  return { products, loading, error, fetchAll, add, remove }
})
