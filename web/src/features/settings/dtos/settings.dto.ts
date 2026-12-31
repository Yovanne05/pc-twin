import { z } from 'zod'
import type { SettingName, SettingsState } from '../models/settings.model'

/** Mirror of the C# `SettingsState`. Both sides are tested against tests/fixtures/settings-state.json. */
export const settingsStateSchema = z.strictObject({
  isServiceAvailable: z.boolean(),
  change: z.enum(['IDLE', 'PENDING', 'CANCELLED', 'FAILED']),
  history: z.strictObject({
    isEnabled: z.boolean(),
    lastRecordedAt: z.iso.datetime({ offset: true }).nullable(),
    sizeBytes: z.number().int().nonnegative(),
  }),
  isHeatAlertEnabled: z.boolean(),
  isFrameRateEnabled: z.boolean(),
}) satisfies z.ZodType<SettingsState>

/** Mirror of the C# `SetSettingRequest`. */
export interface SettingRequest {
  type: 'SET_SETTING'
  setting: SettingName
  isEnabled: boolean
}

/** Mirror of the C# `SetHeatAlertRequest`. */
export interface HeatAlertRequest {
  type: 'SET_HEAT_ALERT'
  isEnabled: boolean
}
