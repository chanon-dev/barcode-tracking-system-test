import { describe, it, expect, vi, beforeEach } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useProducts } from '@/composables/useProducts'
import { useProductStore } from '@/stores/productStore'
import * as productService from '@/services/productService'

vi.mock('@/services/productService')

describe('useProducts', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.clearAllMocks()
  })

  describe('addProduct', () => {
    it('valid code calls service and returns true', async () => {
      const mockProduct = { id: 1, code: 'AB12-CD34-EF56-GH78', createdAt: '2024-01-01T00:00:00Z' }
      vi.mocked(productService.create).mockResolvedValue(mockProduct)

      const { addProduct, formError } = useProducts()
      const result = await addProduct('AB12-CD34-EF56-GH78')

      expect(result).toBe(true)
      expect(formError.value).toBeNull()
      expect(productService.create).toHaveBeenCalledWith({ code: 'AB12-CD34-EF56-GH78' })
      expect(useProductStore().products).toContainEqual(mockProduct)
    })

    it('trims and uppercases input before calling service', async () => {
      const mockProduct = { id: 1, code: 'AB12-CD34-EF56-GH78', createdAt: '2024-01-01T00:00:00Z' }
      vi.mocked(productService.create).mockResolvedValue(mockProduct)

      const { addProduct } = useProducts()
      await addProduct('  ab12-cd34-ef56-gh78  ')

      expect(productService.create).toHaveBeenCalledWith({ code: 'AB12-CD34-EF56-GH78' })
    })

    it('invalid format sets formError and returns false', async () => {
      const { addProduct, formError } = useProducts()
      const result = await addProduct('invalid code!!')

      expect(result).toBe(false)
      expect(formError.value).toBeTruthy()
      expect(productService.create).not.toHaveBeenCalled()
    })

    it('too short code sets formError', async () => {
      const { addProduct, formError } = useProducts()
      const result = await addProduct('AB') // does not match XXXX-XXXX-XXXX-XXXX

      expect(result).toBe(false)
      expect(formError.value).toBeTruthy()
      expect(productService.create).not.toHaveBeenCalled()
    })

    it('when service throws, sets formError from response and returns false', async () => {
      const error = { response: { data: { error: 'Product already exists' } } }
      vi.mocked(productService.create).mockRejectedValue(error)

      const { addProduct, formError } = useProducts()
      const result = await addProduct('AB12-CD34-EF56-GH78')

      expect(result).toBe(false)
      expect(formError.value).toBe('Product already exists')
    })

    it('when service throws without response, sets fallback error message', async () => {
      vi.mocked(productService.create).mockRejectedValue(new Error('Network error'))

      const { addProduct, formError } = useProducts()
      const result = await addProduct('AB12-CD34-EF56-GH78')

      expect(result).toBe(false)
      expect(formError.value).toBe('Failed to add product')
    })
  })

  describe('deleteProduct', () => {
    it('sets deleteTarget to the given product', () => {
      const product = { id: 1, code: 'AB12-CD34-EF56-GH78', createdAt: '2024-01-01T00:00:00Z' }
      const { deleteProduct, deleteTarget } = useProducts()

      deleteProduct(product)

      expect(deleteTarget.value).toEqual(product)
    })
  })

  describe('confirmDelete', () => {
    it('calls service.remove and clears deleteTarget', async () => {
      vi.mocked(productService.remove).mockResolvedValue(undefined)
      const mockProduct = { id: 1, code: 'AB12-CD34-EF56-GH78', createdAt: '2024-01-01T00:00:00Z' }
      vi.mocked(productService.create).mockResolvedValue(mockProduct)

      const { addProduct, deleteProduct, confirmDelete, deleteTarget } = useProducts()
      await addProduct('AB12-CD34-EF56-GH78')
      deleteProduct(mockProduct)
      await confirmDelete()

      expect(productService.remove).toHaveBeenCalledWith(1)
      expect(deleteTarget.value).toBeNull()
      expect(useProductStore().products).not.toContainEqual(mockProduct)
    })

    it('does nothing when deleteTarget is null', async () => {
      const { confirmDelete } = useProducts()
      await confirmDelete()

      expect(productService.remove).not.toHaveBeenCalled()
    })
  })

  describe('cancelDelete', () => {
    it('clears deleteTarget', () => {
      const product = { id: 1, code: 'AB12-CD34-EF56-GH78', createdAt: '2024-01-01T00:00:00Z' }
      const { deleteProduct, cancelDelete, deleteTarget } = useProducts()

      deleteProduct(product)
      cancelDelete()

      expect(deleteTarget.value).toBeNull()
    })
  })
})
