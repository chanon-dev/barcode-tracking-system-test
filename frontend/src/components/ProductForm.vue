<script setup lang="ts">
import { ref } from 'vue'

const props = defineProps<{ error: string | null; loading: boolean }>()
const emit = defineEmits<{ add: [code: string] }>()

const code = ref('')

function submit() {
  if (!code.value.trim()) return
  emit('add', code.value)
  code.value = ''
}
</script>

<template>
  <div class="product-form">
    <div class="form-row">
      <input
        v-model="code"
        type="text"
        placeholder="Product code (e.g. ABC123)"
        :disabled="loading"
        @keyup.enter="submit"
        class="code-input"
      />
      <button :disabled="loading || !code.trim()" @click="submit" class="add-btn">ADD</button>
    </div>
    <p v-if="error" class="error-msg">{{ error }}</p>
  </div>
</template>

<style scoped>
.product-form {
  margin-bottom: 1.5rem;
}
.form-row {
  display: flex;
  gap: 0.5rem;
}
.code-input {
  flex: 1;
  padding: 0.5rem 0.75rem;
  font-size: 1rem;
  border: 1px solid #ccc;
  border-radius: 4px;
}
.add-btn {
  padding: 0.5rem 1.25rem;
  font-size: 1rem;
  background: #2563eb;
  color: #fff;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
.add-btn:disabled {
  background: #93c5fd;
  cursor: not-allowed;
}
.error-msg {
  margin-top: 0.4rem;
  color: #dc2626;
  font-size: 0.875rem;
}
</style>
