import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import ProductTable from '@/components/ProductTable.vue'
import type { Product } from '@/types/product'

vi.mock('jsbarcode', () => ({ default: vi.fn() }))

const mockProducts: Product[] = [
  { id: 1, code: 'ABC123', createdAt: '2024-01-01T00:00:00Z' },
  { id: 2, code: 'DEF456', createdAt: '2024-01-02T00:00:00Z' },
]

describe('ProductTable', () => {
  it('shows empty message when products list is empty', () => {
    const wrapper = mount(ProductTable, { props: { products: [] } })
    expect(wrapper.text()).toContain('No products yet.')
  })

  it('does not show empty message when products exist', () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    expect(wrapper.text()).not.toContain('No products yet.')
  })

  it('renders a row for each product', () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    const rows = wrapper.findAll('tbody tr')
    expect(rows).toHaveLength(2)
  })

  it('renders product code in each row', () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    expect(wrapper.text()).toContain('ABC123')
    expect(wrapper.text()).toContain('DEF456')
  })

  it('renders an svg barcode for each product', () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    const svgs = wrapper.findAll('svg')
    expect(svgs).toHaveLength(2)
  })

  it('renders a delete button for each product', () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    const deleteBtns = wrapper.findAll('.del-btn')
    expect(deleteBtns).toHaveLength(2)
  })

  it('emits "delete" event with the correct product when delete button is clicked', async () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    await wrapper.findAll('.del-btn')[0].trigger('click')

    expect(wrapper.emitted('delete')).toBeTruthy()
    expect(wrapper.emitted('delete')![0]).toEqual([mockProducts[0]])
  })

  it('emits "delete" with the second product when second delete button is clicked', async () => {
    const wrapper = mount(ProductTable, { props: { products: mockProducts } })
    await wrapper.findAll('.del-btn')[1].trigger('click')

    expect(wrapper.emitted('delete')![0]).toEqual([mockProducts[1]])
  })
})
