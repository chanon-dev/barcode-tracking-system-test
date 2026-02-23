<script setup lang="ts">
import { ref, watch } from 'vue'

const props = defineProps<{ error: string | null; loading: boolean }>()
const emit = defineEmits<{ add: [code: string] }>()

const code = ref('')

watch(code, (newVal) => {
  // Remove hyphens and convert to uppercase
  let val = newVal.replace(/-/g, '').toUpperCase()
  // Limit to 16 characters max
  if (val.length > 16) val = val.slice(0, 16)
  
  // Format with hyphens every 4 characters
  const parts = []
  for (let i = 0; i < val.length; i += 4) {
    parts.push(val.slice(i, i + 4))
  }
  
  const formatted = parts.join('-')
  if (code.value !== formatted) {
    code.value = formatted
  }
})

function submit() {
  if (!code.value.trim()) return
  emit('add', code.value)
  code.value = ''
}
</script>

<template>
  <div class="product-form">
    <div class="form-row">
      <label class="form-label">รหัสสินค้า</label>
      <input
        v-model="code"
        type="text"
        placeholder="XXXX-XXXX-XXXX-XXXX"
        maxlength="19"
        :disabled="loading"
        @keyup.enter="submit"
        class="code-input"
      />
      <button :disabled="loading || code.trim().length !== 19" @click="submit" class="add-btn">ADD</button>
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
  align-items: center;
  gap: 1rem;
}
.form-label {
  font-weight: bold;
  white-space: nowrap;
}
.code-input {
  flex: 1;
  padding: 0.6rem 0.75rem;
  font-size: 1rem;
  border: 1px solid #777;
  border-radius: 0;
}
.add-btn {
  padding: 0.6rem 1.75rem;
  font-size: 1rem;
  background: #4a90e2;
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
