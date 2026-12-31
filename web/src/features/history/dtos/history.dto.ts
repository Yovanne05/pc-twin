import { z } from 'zod'
import type { HistoryRange } from '../models/history.model'

const pointSchema = z.strictObject({
  at: z.iso.datetime({ offset: true }),
  average: z.number(),
  max: z.number(),
})

const seriesSchema = z.strictObject({
  componentName: z.string(),
  componentKind: z.enum(['CPU', 'GPU', 'MEMORY', 'MOTHERBOARD', 'STORAGE']),
  points: z.array(pointSchema).nonempty(),
})

/** Mirror of the C# `TemperatureHistory`. Both sides are tested against tests/fixtures/temperature-history.json. */
export const temperatureHistorySchema = z.strictObject({
  range: z.enum(['HOUR', 'DAY', 'MONTH']),
  from: z.iso.datetime({ offset: true }),
  to: z.iso.datetime({ offset: true }),
  stepSeconds: z.number().int().positive(),
  series: z.array(seriesSchema),
})

export type TemperatureHistory = z.infer<typeof temperatureHistorySchema>
export type TemperatureSeries = z.infer<typeof seriesSchema>

/** Mirror of the C# `ShowHistoryRequest`. */
export interface ShowHistoryRequest {
  type: 'SHOW_HISTORY'
  range: HistoryRange
}
