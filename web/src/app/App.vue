<script setup lang="ts">
import { computed, ref, useTemplateRef } from 'vue'
import ComponentList from '@/features/hardware/components/ComponentList.vue'
import FindingList from '@/features/hardware/components/FindingList.vue'
import { createDemoSource } from '@/features/hardware/demoSource'
import type { ComponentKind } from '@/features/hardware/twinState.schema'
import { useTwinState } from '@/features/hardware/useTwinState'
import HeatLegend from '@/features/scene/HeatLegend.vue'
import TwinSceneView, { type PartView } from '@/features/scene/TwinSceneView.vue'
import { createWebViewSource } from '@/shared/bridge/webViewSource'
import AppIcon from '@/shared/ui/AppIcon.vue'
import EmptyState from './EmptyState.vue'
import StatusBadge from './StatusBadge.vue'

const webViewSource = createWebViewSource()
const { status, components, findings, selected, select } = useTwinState(
  webViewSource ?? createDemoSource(),
)
const isExploded = ref(false)
const scene = useTemplateRef('scene')

/** The scene has one part per kind: the hottest component speaks for the others. */
const parts = computed(() => {
  const byKind = new Map<ComponentKind, PartView>()
  for (const component of components.value) {
    const { kind, kindLabel, temperature, temperatureLabel, severity } = component
    const known = byKind.get(kind)
    if (known && (known.temperature ?? 0) >= (temperature ?? 0)) continue
    byKind.set(kind, { label: kindLabel, temperature, temperatureLabel, severity })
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
      <TwinSceneView
        ref="scene"
        :parts="parts"
        :selected-kind="selected?.kind ?? null"
        :exploded="isExploded"
        @pick="selectByKind"
      />
      <header class="toolbar">
        <h1>PC Twin</h1>
        <StatusBadge :status="status" :is-demo="webViewSource === null" />
      </header>
      <footer class="controls">
        <HeatLegend />
        <div class="actions">
          <button type="button" @click="scene?.resetView()">
            <AppIcon name="center" />Recentrer
          </button>
          <button type="button" @click="isExploded = !isExploded">
            <AppIcon :name="isExploded ? 'assemble' : 'explode'" />
            {{ isExploded ? 'Remonter le PC' : 'Éclater la vue' }}
          </button>
        </div>
      </footer>
    </main>

    <aside class="panel" aria-label="Mesures">
      <EmptyState v-if="components.length === 0" :status="status" />
      <template v-else>
        <FindingList :findings="findings" :components="components" @select="select" />
        <ComponentList
          :components="components"
          :selected-id="selected?.id ?? null"
          @select="select"
        />
      </template>
    </aside>
  </div>
</template>

<style scoped>
.layout {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 384px;
  height: 100vh;
}

.stage {
  position: relative;
  min-width: 0;
  min-height: 0;
}

.toolbar,
.controls {
  position: absolute;
  right: 0;
  left: 0;
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px 24px;
  /* The empty space between the controls still turns the PC. */
  pointer-events: none;
}

.toolbar {
  top: 0;
}

.controls {
  bottom: 0;
  flex-wrap: wrap;
  justify-content: space-between;
}

h1 {
  font-size: 1.25rem;
  font-weight: 600;
}

.actions {
  display: flex;
  gap: 8px;
}

.actions button {
  display: flex;
  align-items: center;
  gap: 8px;
  height: 36px;
  padding: 0 12px;
  border: 1px solid var(--border-input);
  border-radius: var(--radius);
  background: var(--bg);
  font-size: 0.875rem;
  pointer-events: auto;
}

.actions button:hover {
  background: var(--surface);
}

.panel {
  display: flex;
  flex-direction: column;
  gap: 24px;
  padding: 16px;
  overflow-y: auto;
  border-left: 1px solid var(--border);
  background: var(--surface);
  scrollbar-gutter: stable;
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
