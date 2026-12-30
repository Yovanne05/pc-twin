<script setup lang="ts">
import { computed, ref } from 'vue'
import ComponentDetails from '@/features/hardware/components/ComponentDetails.vue'
import ComponentList from '@/features/hardware/components/ComponentList.vue'
import FindingList from '@/features/hardware/components/FindingList.vue'
import { createDemoSource } from '@/features/hardware/demoSource'
import type { ComponentKind } from '@/features/hardware/twinState.schema'
import { useTwinState } from '@/features/hardware/useTwinState'
import TwinSceneView from '@/features/scene/TwinSceneView.vue'
import { createWebViewSource } from '@/shared/bridge/webViewSource'
import StatusBadge from './StatusBadge.vue'

const webViewSource = createWebViewSource()
const { status, components, findings, selected, select } = useTwinState(
  webViewSource ?? createDemoSource(),
)
const isExploded = ref(false)

const temperatures = computed(() => {
  const byKind = new Map<ComponentKind, number | null>()
  for (const { kind, temperature } of components.value) {
    const known = byKind.get(kind) ?? null
    byKind.set(kind, temperature === null ? known : Math.max(known ?? temperature, temperature))
  }
  return byKind
})

function selectByKind(kind: ComponentKind | null) {
  select(components.value.find((component) => component.kind === kind)?.id ?? null)
}
</script>

<template>
  <div class="layout">
    <main class="stage">
      <header class="toolbar">
        <h1>PC Twin</h1>
        <StatusBadge :status="status" :is-demo="webViewSource === null" />
        <button
          type="button"
          class="explode"
          :aria-pressed="isExploded"
          @click="isExploded = !isExploded"
        >
          {{ isExploded ? 'Remonter le PC' : 'Éclater la vue' }}
        </button>
      </header>
      <div class="scene">
        <TwinSceneView
          :temperatures="temperatures"
          :selected-kind="selected?.kind ?? null"
          :exploded="isExploded"
          @pick="selectByKind"
        />
      </div>
    </main>

    <aside class="panel" aria-label="Mesures">
      <p v-if="components.length === 0" class="empty">
        Aucune mesure pour l’instant. Démarre le service PC Twin en administrateur.
      </p>
      <template v-else>
        <FindingList :findings="findings" @select="select" />
        <ComponentList
          :components="components"
          :selected-id="selected?.id ?? null"
          @select="select"
        />
        <ComponentDetails v-if="selected" :component="selected" @close="select(null)" />
      </template>
    </aside>
  </div>
</template>

<style scoped>
.layout {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 360px;
  height: 100vh;
}

.stage {
  display: grid;
  grid-template-rows: auto minmax(0, 1fr);
  min-width: 0;
}

.toolbar {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 12px 16px;
}

h1 {
  font-size: 1.25rem;
  font-weight: 600;
}

.explode {
  height: 36px;
  margin-left: auto;
  padding: 0 12px;
  border: 1px solid var(--border-input);
  border-radius: var(--radius);
  background: none;
}

.explode:hover {
  background: var(--surface);
}

.scene {
  min-height: 0;
}

.panel {
  overflow-y: auto;
  border-left: 1px solid var(--border);
  background: var(--surface);
}

.empty {
  padding: 16px;
  color: var(--text-muted);
}

@media (max-width: 767px) {
  .layout {
    grid-template-columns: 1fr;
    grid-template-rows: 55vh 1fr;
  }

  .panel {
    border-top: 1px solid var(--border);
    border-left: 0;
  }
}
</style>
