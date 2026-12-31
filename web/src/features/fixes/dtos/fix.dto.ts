import { z } from 'zod'
import type { FixKind, FixState } from '../models/fix.model'

/** Mirror of the C# `FixState`. Both sides are tested against tests/fixtures/fix-state.json. */
export const fixStateSchema = z.strictObject({
  kind: z.enum(['REFRESH_RATE', 'POWER_PLAN', 'TEMPORARY_FILES']).nullable(),
  status: z.enum(['IDLE', 'RUNNING', 'WAITING_FOR_CONFIRMATION', 'DONE', 'UNDONE', 'FAILED']),
  canUndo: z.boolean(),
  freedBytes: z.number().int().nonnegative().nullable(),
}) satisfies z.ZodType<FixState>

/** Mirror of the C# requests with the same types. */
export type FixRequest =
  { type: 'APPLY_FIX'; fix: FixKind } | { type: 'CONFIRM_FIX' } | { type: 'UNDO_FIX' }
