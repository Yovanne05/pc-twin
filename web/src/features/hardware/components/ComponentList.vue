<script setup lang="ts">
import AppIcon, { type IconName } from '@/shared/ui/AppIcon.vue'
import type { ComponentView } from '../hardware.mapper'
import type { ComponentKind } from '../twinState.schema'
import ComponentDetails from './ComponentDetails.vue'

defineProps<{ components: ComponentView[]; selectedId: string | null }>()
const emit = defineEmits<{ select: [id: string | null] }>()

const ICONS: Record<ComponentKind, IconName> = {
  CPU: 'cpu',
  GPU: 'gpu',
  MEMORY: 'memory',
  MOTHERBOARD: 'motherboard',
  STORAGE: 'storage',
}
</script>

<template>
  <section aria-labelledby="components-title">
    <h2 id="components-title">Composants</h2>
    <ul>
      <li
        v-for="component in components"
        :key="component.id"
        class="card"
        :class="{ selected: component.id === selectedId }"
      >
        <button
          type="button"
          :aria-expanded="component.id === selectedId"
          @click="emit('select', component.id === selectedId ? null : component.id)"
        >
          <AppIcon class="kind-icon" :name="ICONS[component.kind]" />
          <span class="names">
            <span class="name">{{ component.name }}</span>
            <span class="kind">{{ component.kindLabel }}</span>
          </span>
          <span
            v-if="component.temperature !== null"
            class="temperature"
            :class="component.severity?.toLowerCase()"
          >
            <AppIcon v-if="component.severity" class="alert-icon" name="alert" />
            {{ component.temperatureLabel }}
            <span v-if="component.severity" class="sr-only">, trop chaud</span>
          </span>
          <AppIcon class="chevron" name="chevron" />

          <span v-if="component.load" class="load">
            <span>{{ component.load.label }}</span>
            <span class="track" aria-hidden="true">
              <span class="fill" :style="{ width: `${component.load.percent}%` }" />
            </span>
            <span class="load-value">{{ component.load.value }}</span>
          </span>
        </button>
        <ComponentDetails v-if="component.id === selectedId" :component="component" />
      </li>
    </ul>
  </section>
</template>

<style scoped>
h2 {
  margin-bottom: 8px;
  font-size: 1rem;
  font-weight: 600;
}

ul {
  display: grid;
  gap: 8px;
}

.card {
  border: 1px solid var(--border);
  border-radius: var(--radius-lg);
  background: var(--bg);
}

.card:hover {
  border-color: var(--border-input);
}

.selected,
.selected:hover {
  border-color: var(--primary);
}

button {
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto auto;
  align-items: center;
  gap: 12px;
  width: 100%;
  padding: 12px 16px;
  border: 0;
  border-radius: var(--radius-lg);
  background: none;
  text-align: left;
}

.kind-icon {
  color: var(--text-muted);
}

.selected .kind-icon {
  color: var(--primary);
}

.names {
  display: grid;
}

.name {
  font-weight: 600;
  line-height: 1.25;
  overflow-wrap: anywhere;
}

.kind {
  color: var(--text-muted);
  font-size: 0.875rem;
}

.temperature {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 1.25rem;
  font-weight: 600;
}

.warning {
  color: var(--warning);
}

.critical {
  color: var(--danger);
}

.chevron {
  grid-column: 4;
  width: 16px;
  height: 16px;
  color: var(--text-muted);
  transition: transform 150ms ease-out;
}

.selected .chevron {
  transform: rotate(180deg);
}

.load {
  display: grid;
  grid-column: 2 / -1;
  grid-template-columns: auto 1fr auto;
  align-items: center;
  gap: 12px;
  color: var(--text-muted);
  font-size: 0.875rem;
}

.track {
  height: 4px;
  overflow: hidden;
  border-radius: 9999px;
  background: var(--border);
}

.load-value {
  min-width: 44px;
  text-align: right;
}

.fill {
  display: block;
  height: 100%;
  border-radius: inherit;
  background: var(--primary);
}
</style>
