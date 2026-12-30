import { z } from 'zod'
import type { UpdateState } from '../models/update.model'

/** Mirror of the C# `UpdateState`. Both sides are tested against tests/fixtures/update-state.json. */
export const updateStateSchema = z.strictObject({
  status: z.enum(['NONE', 'AVAILABLE', 'INSTALLING', 'CANCELLED', 'FAILED']),
  version: z.string().nullable(),
}) satisfies z.ZodType<UpdateState>

/** Mirror of the C# `InstallUpdateRequest`. The app decides what to install, not the page. */
export interface InstallUpdateRequest {
  type: 'INSTALL_UPDATE'
}
