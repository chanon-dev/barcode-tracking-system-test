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
  <div class="app-container">
    <div class="app">
      <div class="app-content">
        <ProductForm :error="formError" :loading="loading" @add="addProduct" />
        <ProductTable :products="products" @delete="deleteProduct" />

        <ConfirmDialog
          v-if="deleteTarget"
          :message="`ต้องการลบข้อมูล รหัสสินค้า ${deleteTarget?.code} หรือไม่ ?`"
          @confirm="confirmDelete"
          @cancel="cancelDelete"
        />
      </div>
    </div>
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
  font-family: 'Segoe UI', system-ui, sans-serif;
  background: #e2e2e2;
  color: #111827;
}
.app-container {
  padding: 2rem;
}
.app {
  max-width: 1000px;
  margin: 0 auto;
  background: #fff;
  border: 2px solid #555;
  border-top: 20px solid #00a651;
}
.app-content {
  padding: 2rem;
}
</style>
