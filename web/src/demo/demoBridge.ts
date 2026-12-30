import { createDemoState } from './demoState'
import type { SettingRequest } from '@/features/settings/dtos/settings.dto'
import type { SettingsState } from '@/features/settings/models/settings.model'
import type { AppBridge } from '@/shared/bridge/appBridge'

const INTERVAL_MS = 1000

/** Plays the role of the desktop app, to work on the interface in a browser. */
export function createDemoBridge(): AppBridge {
  const settingsListeners = new Set<(payload: unknown) => void>()
  let settings: SettingsState = {
    isServiceAvailable: true,
    change: 'IDLE',
    history: { isEnabled: false, lastRecordedAt: null, sizeBytes: 0 },
  }

  return {
    isDemo: true,
    subscribe(type, listener) {
      if (type === 'SETTINGS') {
        settingsListeners.add(listener)
        listener(settings)
        return () => settingsListeners.delete(listener)
      }

      // The demo has no version to install.
      if (type === 'UPDATE') return () => undefined

      let tick = 0
      const send = () => listener(createDemoState(tick++))
      send()
      const timer = setInterval(send, INTERVAL_MS)
      return () => clearInterval(timer)
    },
    send(request) {
      const { isEnabled } = request as SettingRequest
      const lastRecordedAt = isEnabled ? new Date().toISOString() : settings.history.lastRecordedAt
      settings = { ...settings, history: { isEnabled, lastRecordedAt, sizeBytes: 45_000 } }
      for (const listener of settingsListeners) listener(settings)
    },
  }
}
