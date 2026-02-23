import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import ProductForm from '@/components/ProductForm.vue'

describe('ProductForm', () => {
  it('renders input with correct placeholder', () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    const input = wrapper.find('input')
    expect(input.exists()).toBe(true)
    expect(input.attributes('placeholder')).toContain('XXXX')
  })

  it('ADD button is disabled when input is empty', () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    expect(wrapper.find('button').attributes('disabled')).toBeDefined()
  })

  it('ADD button is disabled when loading is true', async () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: true },
    })
    await wrapper.find('input').setValue('ABCD-1234-EFGH-5678')
    expect(wrapper.find('button').attributes('disabled')).toBeDefined()
  })

  it('ADD button is enabled when input has value and not loading', async () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    await wrapper.find('input').setValue('ABCD-1234-EFGH-5678')
    expect(wrapper.find('button').attributes('disabled')).toBeUndefined()
  })

  it('emits "add" event with input value on button click', async () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    await wrapper.find('input').setValue('ABCD-1234-EFGH-5678')
    await wrapper.find('button').trigger('click')

    expect(wrapper.emitted('add')).toBeTruthy()
    expect(wrapper.emitted('add')![0]).toEqual(['ABCD-1234-EFGH-5678'])
  })

  it('emits "add" event on Enter key', async () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    await wrapper.find('input').setValue('ABCD-1234-EFGH-5678')
    await wrapper.find('input').trigger('keyup.enter')

    expect(wrapper.emitted('add')).toBeTruthy()
  })

  it('clears input after submit', async () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    await wrapper.find('input').setValue('ABCD-1234-EFGH-5678')
    await wrapper.find('button').trigger('click')

    expect((wrapper.find('input').element as HTMLInputElement).value).toBe('')
  })

  it('does not emit when input is whitespace only', async () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    await wrapper.find('input').setValue('   ')
    await wrapper.find('button').trigger('click')

    expect(wrapper.emitted('add')).toBeFalsy()
  })

  it('shows error message when error prop is set', () => {
    const wrapper = mount(ProductForm, {
      props: { error: 'Invalid format', loading: false },
    })
    expect(wrapper.find('.error-msg').text()).toBe('Invalid format')
  })

  it('does not show error message when error prop is null', () => {
    const wrapper = mount(ProductForm, {
      props: { error: null, loading: false },
    })
    expect(wrapper.find('.error-msg').exists()).toBe(false)
  })
})
