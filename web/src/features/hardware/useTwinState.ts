import { useEffect, useMemo, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { toComponentView, toFindingView } from './hardware.mapper'
import { twinStateSchema, type TwinState } from './twinState.schema'

export type TwinStatus = 'waiting' | 'connected' | 'disconnected' | 'incompatible'

interface LastMessage {
  state: TwinState | null
  isIncompatible: boolean
}

/** ViewModel of the main screen: last known state of the PC and current selection. */
export function useTwinState(bridge: AppBridge) {
  const [message, setMessage] = useState<LastMessage>({ state: null, isIncompatible: false })
  const [selectedId, setSelectedId] = useState<string | null>(null)

  useEffect(
    () =>
      bridge.subscribe('TWIN_STATE', (payload) => {
        const result = twinStateSchema.safeParse(payload)
        setMessage((previous) =>
          result.success
            ? { state: result.data, isIncompatible: false }
            : { ...previous, isIncompatible: true },
        )
      }),
    [bridge],
  )

  const { components, findings } = useMemo(() => {
    const raw = message.state?.snapshot?.components ?? []
    const rawFindings = message.state?.findings ?? []
    return {
      components: raw.map((component) => toComponentView(component, rawFindings)),
      findings: rawFindings.map((finding) => toFindingView(finding, raw)),
    }
  }, [message.state])

  return {
    status: toStatus(message),
    components,
    findings,
    selected: components.find((component) => component.id === selectedId) ?? null,
    select: setSelectedId,
  }
}

function toStatus({ state, isIncompatible }: LastMessage): TwinStatus {
  if (isIncompatible) return 'incompatible'
  if (!state) return 'waiting'
  return state.status === 'CONNECTED' ? 'connected' : 'disconnected'
}
