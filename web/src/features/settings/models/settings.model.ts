export type SettingName = 'HISTORY' | 'FRAME_RATE'

/** Result of the last change asked by the user. */
export type SettingChange = 'IDLE' | 'PENDING' | 'CANCELLED' | 'FAILED'

export interface HistoryState {
  isEnabled: boolean
  lastRecordedAt: string | null
  sizeBytes: number
}

export interface SettingsState {
  isServiceAvailable: boolean
  change: SettingChange
  history: HistoryState
  isHeatAlertEnabled: boolean
  isFrameRateEnabled: boolean
}
