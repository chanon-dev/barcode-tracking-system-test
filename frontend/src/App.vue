<script setup lang="ts">
import { onMounted } from 'vue'
import { useProducts } from '@/composables/useProducts'
import ProductForm from '@/components/ProductForm.vue'
import ProductTable from '@/components/ProductTable.vue'
import ConfirmDialog from '@/components/ConfirmDialog.vue'

const {
  products,
  loading,
  formError,
  deleteTarget,
  fetchAll,
  addProduct,
  deleteProduct,
  confirmDelete,
  cancelDelete,
} = useProducts()

onMounted(() => fetchAll())
</script>

<template>
  <div class="app">
    <h1 class="title">Barcode Tracking System</h1>

    <ProductForm :error="formError" :loading="loading" @add="addProduct" />
    <ProductTable :products="products" @delete="deleteProduct" />

    <ConfirmDialog
      v-if="deleteTarget"
      :message="`ลบสินค้า '${deleteTarget?.code}' ใช่หรือไม่?`"
      @confirm="confirmDelete"
      @cancel="cancelDelete"
    />
  </div>
</template>

<style>
*,
*::before,
*::after {
  box-sizing: border-box;
}
body {
  margin: 0;
  font-family: system-ui, sans-serif;
  background: #f9fafb;
  color: #111827;
}
.app {
  max-width: 900px;
  margin: 2rem auto;
  padding: 0 1rem;
}
.title {
  font-size: 1.5rem;
  font-weight: 700;
  margin-bottom: 1.5rem;
}
</style>
