import type { ShowHistoryRequest } from '@/features/history/dtos/history.dto'
import type { HeatAlertRequest, SettingRequest } from '@/features/settings/dtos/settings.dto'
import type { SettingsState } from '@/features/settings/models/settings.model'
import type { AppBridge, AppMessageType } from '@/shared/bridge/appBridge'
import { createDemoHistory } from './demoHistory'
import { createDemoState } from './demoState'

const INTERVAL_MS = 1000

type Listener = (payload: unknown) => void

/** Plays the role of the desktop app, to work on the interface in a browser. */
export function createDemoBridge(): AppBridge {
  const listeners = new Map<AppMessageType, Set<Listener>>()
  let settings: SettingsState = {
    isServiceAvailable: true,
    change: 'IDLE',
    history: { isEnabled: true, lastRecordedAt: new Date().toISOString(), sizeBytes: 45_000 },
    isHeatAlertEnabled: true,
  }

  function publish(type: AppMessageType, payload: unknown) {
    for (const listener of listeners.get(type) ?? []) listener(payload)
  }

  function changeSettings(changes: Partial<SettingsState>) {
    settings = { ...settings, ...changes }
    publish('SETTINGS', settings)
  }

  return {
    isDemo: true,
    subscribe(type, listener) {
      if (type === 'TWIN_STATE') return playTwinStates(listener)

      const known = listeners.get(type) ?? new Set()
      listeners.set(type, known.add(listener))
      if (type === 'SETTINGS') listener(settings)
      return () => known.delete(listener)
    },
    send(message) {
      const request = message as ShowHistoryRequest | SettingRequest | HeatAlertRequest
      switch (request.type) {
        case 'SHOW_HISTORY':
          publish('HISTORY', createDemoHistory(request.range, Date.now()))
          break
        case 'SET_HEAT_ALERT':
          changeSettings({ isHeatAlertEnabled: request.isEnabled })
          break
        case 'SET_SETTING':
          changeSettings({ history: { ...settings.history, isEnabled: request.isEnabled } })
          break
      }
    },
  }
}

function playTwinStates(listener: Listener) {
  let tick = 0
  const send = () => listener(createDemoState(tick++))
  send()
  const timer = setInterval(send, INTERVAL_MS)
  return () => clearInterval(timer)
}
