import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import ConfirmDialog from '@/components/ConfirmDialog.vue'

describe('ConfirmDialog', () => {
  it('renders the message prop', () => {
    const wrapper = mount(ConfirmDialog, {
      props: { message: 'Are you sure you want to delete?' },
    })
    expect(wrapper.text()).toContain('Are you sure you want to delete?')
  })

  it('shows product code in the message', () => {
    const code = 'A1B2-C3D4-E5F6-G7H8'
    const wrapper = mount(ConfirmDialog, {
      props: { message: `ต้องการลบข้อมูล รหัสสินค้า ${code} หรือไม่ ?` },
    })
    expect(wrapper.text()).toContain(code)
  })

  it('emits "confirm" when ตกลง button is clicked', async () => {
    const wrapper = mount(ConfirmDialog, {
      props: { message: 'Are you sure?' },
    })
    await wrapper.find('.btn-confirm').trigger('click')

    expect(wrapper.emitted('confirm')).toBeTruthy()
  })

  it('emits "cancel" when ยกเลิก button is clicked', async () => {
    const wrapper = mount(ConfirmDialog, {
      props: { message: 'Are you sure?' },
    })
    await wrapper.find('.btn-cancel').trigger('click')

    expect(wrapper.emitted('cancel')).toBeTruthy()
  })

  it('emits "cancel" when overlay background is clicked', async () => {
    const wrapper = mount(ConfirmDialog, {
      props: { message: 'Are you sure?' },
      attachTo: document.body,
    })
    await wrapper.find('.overlay').trigger('click')

    expect(wrapper.emitted('cancel')).toBeTruthy()
    wrapper.unmount()
  })

  it('renders both ตกลง and ยกเลิก buttons', () => {
    const wrapper = mount(ConfirmDialog, {
      props: { message: 'Are you sure?' },
    })
    expect(wrapper.find('.btn-confirm').text()).toBe('ตกลง')
    expect(wrapper.find('.btn-cancel').text()).toBe('ยกเลิก')
  })
})
