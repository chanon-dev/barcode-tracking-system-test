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
        <th>#</th>
        <th>Code</th>
        <th>Barcode</th>
        <th>Created At</th>
        <th></th>
      </tr>
    </thead>
    <tbody>
      <tr v-if="products.length === 0">
        <td colspan="5" class="empty">No products yet.</td>
      </tr>
      <tr v-for="(p, i) in products" :key="p.id">
        <td>{{ i + 1 }}</td>
        <td class="code-cell">{{ p.code }}</td>
        <td>
          <svg :ref="(el) => renderBarcode(el as Element, p.code)" />
        </td>
        <td>{{ new Date(p.createdAt).toLocaleString() }}</td>
        <td>
          <button class="del-btn" @click="emit('delete', p)">Delete</button>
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
  padding: 0.6rem 0.75rem;
  border: 1px solid #e5e7eb;
  text-align: left;
}
.product-table thead {
  background: #f3f4f6;
}
.code-cell {
  font-family: monospace;
  font-weight: 600;
}
.empty {
  text-align: center;
  color: #9ca3af;
  padding: 1.5rem;
}
.del-btn {
  padding: 0.3rem 0.75rem;
  background: #ef4444;
  color: #fff;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 0.85rem;
}
.del-btn:hover {
  background: #dc2626;
}
</style>
