import { useCallback, useEffect, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import {
  settingsStateSchema,
  type HeatAlertRequest,
  type SettingRequest,
} from '../dtos/settings.dto'
import type { SettingName, SettingsState } from '../models/settings.model'

/** The app owns the settings: the page shows the last known state and asks for changes. */
export function useSettings(bridge: AppBridge) {
  const [settings, setSettings] = useState<SettingsState | null>(null)

  useEffect(
    () =>
      bridge.subscribe('SETTINGS', (payload) => {
        const result = settingsStateSchema.safeParse(payload)
        if (result.success) setSettings(result.data)
        else console.error('Unreadable settings', result.error)
      }),
    [bridge],
  )

  const change = useCallback(
    (setting: SettingName, isEnabled: boolean) => {
      bridge.send({ type: 'SET_SETTING', setting, isEnabled } satisfies SettingRequest)
    },
    [bridge],
  )

  const changeHeatAlert = useCallback(
    (isEnabled: boolean) => {
      bridge.send({ type: 'SET_HEAT_ALERT', isEnabled } satisfies HeatAlertRequest)
    },
    [bridge],
  )

  return { settings, change, changeHeatAlert }
}
