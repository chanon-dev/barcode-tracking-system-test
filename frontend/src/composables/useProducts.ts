import { ref } from 'vue'
import { useProductStore } from '@/stores/productStore'
import type { Product } from '@/types/product'

import { storeToRefs } from 'pinia'

const CODE_PATTERN = /^[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}$/

export function useProducts() {
  const store = useProductStore()
  const { products, loading } = storeToRefs(store)
  const formError = ref<string | null>(null)
  const deleteTarget = ref<Product | null>(null)

  async function addProduct(code: string): Promise<boolean> {
    formError.value = null
    const trimmed = code.trim().toUpperCase()

    if (!CODE_PATTERN.test(trimmed)) {
      formError.value = 'Invalid format: use XXXX-XXXX-XXXX-XXXX (A–Z, 0–9)'
      return false
    }

    try {
      await store.add(trimmed)
      return true
    } catch (err: any) {
      const msg = err?.response?.data?.error ?? 'Failed to add product'
      formError.value = msg
      return false
    }
  }

  function deleteProduct(product: Product) {
    deleteTarget.value = product
  }

  async function confirmDelete(): Promise<void> {
    if (!deleteTarget.value) return
    await store.remove(deleteTarget.value.id)
    deleteTarget.value = null
  }

  function cancelDelete() {
    deleteTarget.value = null
  }

  return {
    products,
    loading,
    formError,
    deleteTarget,
    fetchAll: store.fetchAll,
    addProduct,
    deleteProduct,
    confirmDelete,
    cancelDelete,
  }
}
