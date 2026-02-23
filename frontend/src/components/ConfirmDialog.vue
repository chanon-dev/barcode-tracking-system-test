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
  border: 1px solid #777;
  padding: 3rem 2rem 2rem;
  min-width: 450px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  text-align: center;
}
.message {
  margin: 0 0 2.5rem;
  font-size: 1.1rem;
}
.actions {
  display: flex;
  gap: 1rem;
  justify-content: center;
}
.btn-confirm {
  padding: 0.5rem 1.5rem;
  background: #007bff;
  color: #fff;
  border: 1px solid #007bff;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1rem;
}
.btn-cancel {
  padding: 0.5rem 1.5rem;
  background: #e30a17;
  color: #fff;
  border: 2px solid #00a651;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1rem;
}
</style>
