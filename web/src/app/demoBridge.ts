import { createDemoState } from '@/features/hardware/demoState'
import type { AppBridge } from '@/shared/bridge/appBridge'

const INTERVAL_MS = 1000

/** Plays the role of the desktop app, to work on the interface in a browser. */
export function createDemoBridge(): AppBridge {
  return {
    isDemo: true,
    subscribe(type, listener) {
      if (type !== 'TWIN_STATE') return () => undefined

      let tick = 0
      const send = () => listener(createDemoState(tick++))
      send()
      const timer = setInterval(send, INTERVAL_MS)
      return () => clearInterval(timer)
    },
    send: () => undefined,
  }
}
