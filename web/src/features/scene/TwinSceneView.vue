<script lang="ts">
import type { ComponentKind, Severity } from '@/features/hardware/twinState.schema'

export interface PartView {
  label: string
  temperature: number | null
  temperatureLabel: string
  severity: Severity | null
}
</script>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, useTemplateRef, watch } from 'vue'
import { TwinScene, type LabelPosition } from './twinScene'

const props = defineProps<{
  parts: ReadonlyMap<ComponentKind, PartView>
  selectedKind: ComponentKind | null
  exploded: boolean
}>()
const emit = defineEmits<{ pick: [kind: ComponentKind | null] }>()

const canvas = useTemplateRef('canvas')
const labels = useTemplateRef('labels')
const isUnavailable = ref(false)
const hoveredKind = ref<ComponentKind | null>(null)
let scene: TwinScene | null = null

const temperatures = computed(
  () => new Map([...props.parts].map(([kind, part]) => [kind, part.temperature])),
)
/** Only the parts that matter right now, so that labels do not hide the PC. */
const shownParts = computed(() =>
  [...props.parts]
    .map(([kind, part]) => ({ kind, ...part }))
    .filter(
      ({ kind, severity }) =>
        severity !== null || kind === props.selectedKind || kind === hoveredKind.value,
    ),
)

function placeLabels(positionOf: LabelPosition) {
  for (const label of labels.value ?? []) {
    const position = positionOf(label.dataset.kind as ComponentKind)
    if (position) label.style.transform = `translate(${position.x}px, ${position.y}px)`
  }
}

onMounted(() => {
  if (!canvas.value) return
  try {
    scene = new TwinScene(canvas.value, {
      reducedMotion: window.matchMedia('(prefers-reduced-motion: reduce)').matches,
      onPick: (kind) => {
        emit('pick', kind)
      },
      onHover: (kind) => {
        hoveredKind.value = kind
      },
      onRender: placeLabels,
    })
  } catch (error) {
    console.error('3D view unavailable', error)
    isUnavailable.value = true
    return
  }
  scene.setTemperatures(temperatures.value)
  scene.setSelected(props.selectedKind)
  scene.setExploded(props.exploded)
})

onBeforeUnmount(() => scene?.dispose())

watch(temperatures, (current) => scene?.setTemperatures(current))
watch(
  () => props.selectedKind,
  (kind) => scene?.setSelected(kind),
)
watch(
  () => props.exploded,
  (isExploded) => scene?.setExploded(isExploded),
)
watch(
  () => shownParts.value.map(({ kind }) => kind).join(),
  () => scene?.refresh(),
  { flush: 'post' },
)

defineExpose({
  resetView: () => scene?.resetView(),
})
</script>

<template>
  <p v-if="isUnavailable" class="fallback" role="status">
    La vue 3D n’est pas disponible sur ce PC. Les mesures restent visibles dans la liste.
  </p>
  <div v-else class="view">
    <canvas
      ref="canvas"
      role="img"
      aria-label="PC en 3D. Chaque pièce est aussi accessible dans la liste des composants."
    />
    <!-- Same information as the list, so hidden from screen readers. -->
    <div
      v-for="part in shownParts"
      :key="part.kind"
      ref="labels"
      class="anchor"
      :data-kind="part.kind"
      aria-hidden="true"
    >
      <span class="label" :class="part.severity?.toLowerCase()">
        {{ part.label }}
        <strong v-if="part.temperature !== null">{{ part.temperatureLabel }}</strong>
      </span>
    </div>
  </div>
</template>

<style scoped>
.view {
  position: relative;
  height: 100%;
  overflow: hidden;
}

canvas {
  display: block;
  width: 100%;
  height: 100%;
  touch-action: none;
}

.anchor {
  position: absolute;
  top: 0;
  left: 0;
  pointer-events: none;
}

.label {
  position: absolute;
  bottom: 16px;
  left: 0;
  display: flex;
  gap: 8px;
  padding: 4px 12px;
  border: 1px solid var(--border-input);
  border-radius: var(--radius);
  background: var(--bg);
  font-size: 0.875rem;
  white-space: nowrap;
  transform: translateX(-50%);
}

/* Line from the label down to the part. */
.label::after {
  position: absolute;
  top: 100%;
  left: 50%;
  width: 1px;
  height: 16px;
  background: var(--border-input);
  content: '';
}

.warning {
  border-color: var(--warning);
}

.warning strong {
  color: var(--warning);
}

.critical {
  border-color: var(--danger);
}

.critical strong {
  color: var(--danger);
}

.fallback {
  display: grid;
  place-content: center;
  height: 100%;
  padding: 24px;
  color: var(--text-muted);
}
</style>
