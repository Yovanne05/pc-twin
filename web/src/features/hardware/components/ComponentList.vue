<script setup lang="ts">
import type { ComponentView } from '../hardware.mapper'

defineProps<{ components: ComponentView[]; selectedId: string | null }>()
const emit = defineEmits<{ select: [id: string] }>()
</script>

<template>
  <ul class="list">
    <li v-for="component in components" :key="component.id">
      <button
        type="button"
        class="row"
        :aria-pressed="component.id === selectedId"
        @click="emit('select', component.id)"
      >
        <span class="names">
          <span class="kind">{{ component.kindLabel }}</span>
          <span class="name">{{ component.name }}</span>
        </span>
        <span class="temperature" :class="component.severity?.toLowerCase()">
          <span v-if="component.severity" aria-hidden="true">▲</span>
          {{ component.temperatureLabel }}
          <span v-if="component.severity" class="sr-only">, trop chaud</span>
        </span>
      </button>
    </li>
  </ul>
</template>

<style scoped>
.row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  width: 100%;
  padding: 8px 12px;
  border: 0;
  border-bottom: 1px solid var(--border);
  background: none;
  text-align: left;
}

.row:hover {
  background: var(--bg);
}

.row[aria-pressed='true'] {
  background: var(--bg);
  box-shadow: inset 3px 0 var(--primary);
}

.names {
  display: grid;
  min-width: 0;
}

.kind {
  color: var(--text-muted);
  font-size: 0.875rem;
}

.name {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.temperature {
  flex: none;
  font-weight: 600;
}

.warning {
  color: var(--warning);
}

.critical {
  color: var(--danger);
}

.sr-only {
  position: absolute;
  width: 1px;
  height: 1px;
  overflow: hidden;
  clip-path: inset(50%);
}
</style>
