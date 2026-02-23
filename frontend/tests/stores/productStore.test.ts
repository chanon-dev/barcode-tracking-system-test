import { describe, it, expect, vi, beforeEach } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useProductStore } from '@/stores/productStore'
import * as productService from '@/services/productService'

vi.mock('@/services/productService')

describe('productStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.clearAllMocks()
  })

  describe('fetchAll', () => {
    it('sets products from service response', async () => {
      const mockProducts = [
        { id: 1, code: 'ABC123', createdAt: '2024-01-01T00:00:00Z' },
        { id: 2, code: 'DEF456', createdAt: '2024-01-02T00:00:00Z' },
      ]
      vi.mocked(productService.getAll).mockResolvedValue(mockProducts)

      const store = useProductStore()
      await store.fetchAll()

      expect(store.products).toEqual(mockProducts)
      expect(store.loading).toBe(false)
      expect(store.error).toBeNull()
    })

    it('returns empty array when service returns empty list', async () => {
      vi.mocked(productService.getAll).mockResolvedValue([])

      const store = useProductStore()
      await store.fetchAll()

      expect(store.products).toEqual([])
    })

    it('sets error message when service throws', async () => {
      vi.mocked(productService.getAll).mockRejectedValue(new Error('Network error'))

      const store = useProductStore()
      await store.fetchAll()

      expect(store.error).toBe('Failed to fetch products')
      expect(store.products).toEqual([])
      expect(store.loading).toBe(false)
    })
  })

  describe('add', () => {
    it('pushes new product into the list', async () => {
      const mockProduct = { id: 1, code: 'ABC123', createdAt: '2024-01-01T00:00:00Z' }
      vi.mocked(productService.create).mockResolvedValue(mockProduct)

      const store = useProductStore()
      await store.add('ABC123')

      expect(store.products).toContainEqual(mockProduct)
      expect(productService.create).toHaveBeenCalledWith({ code: 'ABC123' })
    })

    it('appends to existing products', async () => {
      const first = { id: 1, code: 'ABC123', createdAt: '2024-01-01T00:00:00Z' }
      const second = { id: 2, code: 'DEF456', createdAt: '2024-01-02T00:00:00Z' }
      vi.mocked(productService.create).mockResolvedValueOnce(first).mockResolvedValueOnce(second)

      const store = useProductStore()
      await store.add('ABC123')
      await store.add('DEF456')

      expect(store.products).toHaveLength(2)
    })
  })

  describe('remove', () => {
    it('filters out product by id', async () => {
      vi.mocked(productService.remove).mockResolvedValue(undefined)

      const store = useProductStore()
      store.products.push(
        { id: 1, code: 'ABC123', createdAt: '2024-01-01T00:00:00Z' },
        { id: 2, code: 'DEF456', createdAt: '2024-01-02T00:00:00Z' },
      )

      await store.remove(1)

      expect(store.products).toHaveLength(1)
      expect(store.products[0].id).toBe(2)
      expect(productService.remove).toHaveBeenCalledWith(1)
    })

    it('calls service.remove with correct id', async () => {
      vi.mocked(productService.remove).mockResolvedValue(undefined)

      const store = useProductStore()
      store.products.push({ id: 5, code: 'XYZ999', createdAt: '2024-01-01T00:00:00Z' })
      await store.remove(5)

      expect(productService.remove).toHaveBeenCalledWith(5)
    })
  })
})
