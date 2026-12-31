import { z } from 'zod'
import type { GamesState } from '../models/games.model'

const figuresSchema = z.strictObject({
  sessionCount: z.number().int().positive(),
  framesPerSecond: z.number().nullable(),
  cpuCelsius: z.number().nullable(),
  gpuCelsius: z.number().nullable(),
})

const sessionSchema = z.strictObject({
  game: z.string(),
  startedAt: z.iso.datetime({ offset: true }),
  minutes: z.number().int(),
  limit: z.enum(['UNCLEAR', 'GPU', 'CPU', 'SCREEN']),
  limitPercent: z.number(),
  framesPerSecond: z.number().nullable(),
  stutters: z.number().int().nullable(),
  cpuLoad: z.number().nullable(),
  gpuLoad: z.number().nullable(),
  highestCpuCelsius: z.number().nullable(),
  highestGpuCelsius: z.number().nullable(),
  highestMemoryLoad: z.number().nullable(),
  wasGpuSlowedByHeat: z.boolean(),
  backgroundPrograms: z.array(z.strictObject({ name: z.string(), percent: z.number() })),
})

/** Mirror of the C# `GamesState`. Both sides are tested against tests/fixtures/games-state.json. */
export const gamesStateSchema = z.strictObject({
  currentGame: z.string().nullable(),
  sessions: z.array(sessionSchema),
  advice: z.strictObject({
    target: z.enum(['NOT_ENOUGH_GAMES', 'UNCLEAR', 'MEMORY', 'CPU', 'GPU', 'NOTHING']),
    matchingSessions: z.number().int(),
    sessionCount: z.number().int(),
  }),
  lastChange: z
    .strictObject({ at: z.iso.datetime({ offset: true }), label: z.string() })
    .nullable(),
  comparisons: z.array(
    z.strictObject({ game: z.string(), before: figuresSchema, after: figuresSchema }),
  ),
}) satisfies z.ZodType<GamesState>

/** Mirror of the C# requests with the same types. */
export type GamesRequest = { type: 'MARK_CHANGE'; label: string } | { type: 'CLEAR_CHANGE' }
