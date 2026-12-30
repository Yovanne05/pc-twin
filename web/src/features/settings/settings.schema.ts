import { z } from 'zod'

/** Mirror of the C# `SettingsState`. Both sides are tested against tests/fixtures/settings-state.json. */
export const settingsStateSchema = z.strictObject({
  isServiceAvailable: z.boolean(),
  change: z.enum(['IDLE', 'PENDING', 'CANCELLED', 'FAILED']),
  history: z.strictObject({
    isEnabled: z.boolean(),
    lastRecordedAt: z.iso.datetime({ offset: true }).nullable(),
    sizeBytes: z.number().int().nonnegative(),
  }),
})

export type SettingsState = z.infer<typeof settingsStateSchema>

/** Settings the app accepts to change. Mirror of the C# `ServiceSetting`. */
export type SettingName = 'HISTORY'

export interface SettingRequest {
  type: 'SET_SETTING'
  setting: SettingName
  isEnabled: boolean
}
