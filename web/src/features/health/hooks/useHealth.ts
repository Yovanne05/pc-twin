import { useEffect, useMemo, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { healthStateSchema, type HealthRequest } from '../dtos/health.dto'
import type { HealthState } from '../models/health.model'

/** ViewModel of the health screen. The app owns the state: the page only asks for changes. */
export function useHealth(bridge: AppBridge) {
  const [health, setHealth] = useState<HealthState | null>(null)

  useEffect(
    () =>
      bridge.subscribe('HEALTH', (payload) => {
        const result = healthStateSchema.safeParse(payload)
        if (result.success) setHealth(result.data)
        else console.error('Unreadable health', result.error)
      }),
    [bridge],
  )

  const actions = useMemo(() => {
    const send = (request: HealthRequest) => bridge.send(request)
    return {
      setPowerSupply: (watts: number | null) => send({ type: 'SET_POWER_SUPPLY', watts }),
      setStartupProgram: (id: string, isEnabled: boolean) =>
        send({ type: 'SET_STARTUP_PROGRAM', id, isEnabled }),
      openStartupSettings: () => send({ type: 'OPEN_STARTUP_SETTINGS' }),
    }
  }, [bridge])

  return { health, ...actions }
}
