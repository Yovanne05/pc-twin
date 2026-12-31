import { z } from 'zod'
import type { HealthState } from '../models/health.model'

/** Mirror of the C# `HealthState`. Both sides are tested against tests/fixtures/health-state.json. */
export const healthStateSchema = z.strictObject({
  incidents: z.array(
    z.strictObject({
      at: z.iso.datetime({ offset: true }),
      kind: z.enum([
        'UNEXPECTED_SHUTDOWN',
        'BLUE_SCREEN',
        'HARDWARE_ERROR',
        'DISPLAY_DRIVER_RESET',
        'DISK_ERROR',
      ]),
    }),
  ),
  peakWatts: z.number().int().nullable(),
  powerSupplyWatts: z.number().int().nullable(),
  startupPrograms: z.array(
    z.strictObject({
      id: z.string(),
      name: z.string(),
      isEnabled: z.boolean(),
      canChange: z.boolean(),
    }),
  ),
}) satisfies z.ZodType<HealthState>

/** Mirror of the C# requests with the same types. */
export type HealthRequest =
  | { type: 'SET_POWER_SUPPLY'; watts: number | null }
  | { type: 'SET_STARTUP_PROGRAM'; id: string; isEnabled: boolean }
  | { type: 'OPEN_STARTUP_SETTINGS' }
