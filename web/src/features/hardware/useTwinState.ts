import { computed, onScopeDispose, ref, shallowRef } from 'vue'
import type { MessageSource } from '@/shared/bridge/messageSource'
import { toComponentView, toFindingView } from './hardware.mapper'
import { twinStateSchema, type TwinState } from './twinState.schema'

export type TwinStatus = 'waiting' | 'connected' | 'disconnected' | 'incompatible'

/** ViewModel of the main screen: last known state of the PC and current selection. */
export function useTwinState(source: MessageSource) {
  const state = shallowRef<TwinState | null>(null)
  const isIncompatible = ref(false)
  const selectedId = ref<string | null>(null)

  const status = computed<TwinStatus>(() => {
    if (isIncompatible.value) return 'incompatible'
    if (!state.value) return 'waiting'
    return state.value.status === 'CONNECTED' ? 'connected' : 'disconnected'
  })
  const rawComponents = computed(() => state.value?.snapshot?.components ?? [])
  const findings = computed(() =>
    (state.value?.findings ?? []).map((finding) => toFindingView(finding, rawComponents.value)),
  )
  const components = computed(() =>
    rawComponents.value.map((item) => toComponentView(item, state.value?.findings ?? [])),
  )
  const selected = computed(
    () => components.value.find((component) => component.id === selectedId.value) ?? null,
  )

  function select(id: string | null) {
    selectedId.value = id
  }

  const stop = source.subscribe((message) => {
    const result = twinStateSchema.safeParse(message)
    isIncompatible.value = !result.success
    if (result.success) state.value = result.data
  })
  onScopeDispose(stop)

  return { status, components, findings, selected, select }
}
