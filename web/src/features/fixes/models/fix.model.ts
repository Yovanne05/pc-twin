export type FixKind = 'REFRESH_RATE' | 'POWER_PLAN' | 'TEMPORARY_FILES'

/** `WAITING_FOR_CONFIRMATION`: applied, but the app goes back by itself without an answer. */
export type FixStatus =
  'IDLE' | 'RUNNING' | 'WAITING_FOR_CONFIRMATION' | 'DONE' | 'UNDONE' | 'FAILED'

export interface FixState {
  /** Null when nothing was asked. */
  kind: FixKind | null
  status: FixStatus
  canUndo: boolean
  /** Only for the temporary files. */
  freedBytes: number | null
}
