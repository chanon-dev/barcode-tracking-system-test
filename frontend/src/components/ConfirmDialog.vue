<script setup lang="ts">
defineProps<{ message: string }>()
const emit = defineEmits<{ confirm: []; cancel: [] }>()
</script>

<template>
  <div class="overlay" @click.self="emit('cancel')">
    <div class="dialog">
      <p class="message">{{ message }}</p>
      <div class="actions">
        <button class="btn-confirm" @click="emit('confirm')">ตกลง</button>
        <button class="btn-cancel" @click="emit('cancel')">ยกเลิก</button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.4);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 100;
}
.dialog {
  background: #fff;
  border-radius: 8px;
  padding: 2rem;
  min-width: 300px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.2);
}
.message {
  margin: 0 0 1.5rem;
  font-size: 1rem;
}
.actions {
  display: flex;
  gap: 0.75rem;
  justify-content: flex-end;
}
.btn-confirm {
  padding: 0.5rem 1.25rem;
  background: #ef4444;
  color: #fff;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
.btn-cancel {
  padding: 0.5rem 1.25rem;
  background: #e5e7eb;
  color: #374151;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
</style>
