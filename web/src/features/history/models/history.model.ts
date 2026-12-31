import type { ComponentKind } from '@/features/hardware/models/hardware.model'

export type HistoryRange = 'HOUR' | 'DAY' | 'MONTH'

/** Times are in milliseconds, temperatures in °C. */
export interface CurvePoint {
  at: number
  average: number
  max: number
}

export interface CurveView {
  key: string
  name: string
  kind: ComponentKind
  /** Color of the curve, from 1 to 5. Null: too many curves, so this one only appears in the table. */
  slot: number | null
  points: CurvePoint[]
  min: number
  average: number
  max: number
}

/** Something that happened, shown on the curves. */
export interface HistoryEvent {
  at: number
  label: string
}

export interface HistoryView {
  range: HistoryRange
  from: number
  to: number
  step: number
  curves: CurveView[]
}
