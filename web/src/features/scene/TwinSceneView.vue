<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref, useTemplateRef, watch } from 'vue'
import type { ComponentKind } from '@/features/hardware/twinState.schema'
import { TwinScene } from './twinScene'

const props = defineProps<{
  temperatures: ReadonlyMap<ComponentKind, number | null>
  selectedKind: ComponentKind | null
  exploded: boolean
}>()
const emit = defineEmits<{ pick: [kind: ComponentKind | null] }>()

const canvas = useTemplateRef('canvas')
const isUnavailable = ref(false)
let scene: TwinScene | null = null

onMounted(() => {
  if (!canvas.value) return
  try {
    scene = new TwinScene(canvas.value, {
      reducedMotion: window.matchMedia('(prefers-reduced-motion: reduce)').matches,
      onPick: (kind) => {
        emit('pick', kind)
      },
    })
  } catch (error) {
    console.error('3D view unavailable', error)
    isUnavailable.value = true
    return
  }
  scene.setTemperatures(props.temperatures)
  scene.setSelected(props.selectedKind)
  scene.setExploded(props.exploded)
})

onBeforeUnmount(() => scene?.dispose())

watch(
  () => props.temperatures,
  (temperatures) => scene?.setTemperatures(temperatures),
)
watch(
  () => props.selectedKind,
  (kind) => scene?.setSelected(kind),
)
watch(
  () => props.exploded,
  (isExploded) => scene?.setExploded(isExploded),
)
</script>

<template>
  <p v-if="isUnavailable" class="fallback" role="status">
    La vue 3D n’est pas disponible sur ce PC. Les mesures restent visibles dans la liste.
  </p>
  <canvas
    v-else
    ref="canvas"
    role="img"
    aria-label="PC en 3D. Chaque pièce est aussi accessible dans la liste des composants."
  />
</template>

<style scoped>
canvas {
  display: block;
  width: 100%;
  height: 100%;
  touch-action: none;
}

.fallback {
  display: grid;
  place-content: center;
  height: 100%;
  padding: 24px;
  color: var(--text-muted);
}
</style>
