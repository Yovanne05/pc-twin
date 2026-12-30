<script setup lang="ts">
import type { ComponentView } from '../hardware.mapper'

defineProps<{ component: ComponentView }>()
const emit = defineEmits<{ close: [] }>()
</script>

<template>
  <section class="details" aria-labelledby="details-title">
    <header>
      <h2 id="details-title">{{ component.name }}</h2>
      <button type="button" class="close" @click="emit('close')">Fermer</button>
    </header>
    <p v-if="component.sensors.length === 0" class="empty">Aucun capteur lisible.</p>
    <dl v-else>
      <div v-for="sensor in component.sensors" :key="sensor.id">
        <dt>{{ sensor.name }}</dt>
        <dd>{{ sensor.value }}</dd>
      </div>
    </dl>
  </section>
</template>

<style scoped>
.details {
  padding: 16px 12px;
}

header {
  display: flex;
  align-items: start;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 8px;
}

h2 {
  font-size: 1rem;
  font-weight: 600;
}

.close {
  padding: 4px 8px;
  border: 1px solid var(--border-input);
  border-radius: var(--radius);
  background: none;
  font-size: 0.875rem;
}

dl div {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  padding: 4px 0;
  font-size: 0.875rem;
}

dt,
.empty {
  color: var(--text-muted);
}
</style>
