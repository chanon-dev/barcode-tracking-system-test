<script setup lang="ts">
import { onMounted, ref } from 'vue'
import JsBarcode from 'jsbarcode'
import type { Product } from '@/types/product'

const props = defineProps<{ products: Product[] }>()
const emit = defineEmits<{ delete: [product: Product] }>()

function renderBarcode(el: Element | null, code: string) {
  if (!el) return
  JsBarcode(el as SVGElement, code, { format: 'CODE39', width: 1.5, height: 40, displayValue: false })
}
</script>

<template>
  <table class="product-table">
    <thead>
      <tr>
        <th style="width: 5%">Id</th>
        <th style="width: 25%">รหัสสินค้า (16 หลัก)</th>
        <th style="width: 60%">บาร์โค้ดสินค้า</th>
        <th style="width: 10%">Action</th>
      </tr>
    </thead>
    <tbody>
      <tr v-if="products.length === 0">
        <td colspan="4" class="empty">No products yet.</td>
      </tr>
      <tr v-for="(p, i) in products" :key="p.id">
        <td>{{ i + 1 }}</td>
        <td class="code-cell">{{ p.code }}</td>
        <td class="barcode-cell">
          <svg :ref="(el) => renderBarcode(el as Element, p.code)" />
        </td>
        <td>
          <button class="del-btn" @click="emit('delete', p)">ลบ</button>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
.product-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.95rem;
}
.product-table th,
.product-table td {
  padding: 0.8rem 0.5rem;
  border: 1px solid #777;
  text-align: center;
  vertical-align: middle;
}
.product-table thead {
  background: #0eb1f0;
  color: #000;
}
.code-cell {
  font-family: inherit;
  font-weight: 500;
}
.barcode-cell svg {
  height: 40px;
  width: auto;
  max-width: 100%;
}
.empty {
  text-align: center;
  color: #9ca3af;
  padding: 1.5rem;
}
.del-btn {
  padding: 0.4rem 1.25rem;
  background: #e30a17;
  color: #fff;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 0.95rem;
}
.del-btn:hover {
  background: #c10813;
}
</style>
