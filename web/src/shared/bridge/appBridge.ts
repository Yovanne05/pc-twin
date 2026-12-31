import { z } from 'zod'

/** Kinds of messages sent by the app. The content is untrusted until a feature has parsed it. */
const messageTypeSchema = z.enum([
  'TWIN_STATE',
  'SETTINGS',
  'UPDATE',
  'HISTORY',
  'HEALTH',
  'GAMES',
  'FIX',
])

export type AppMessageType = z.infer<typeof messageTypeSchema>

const messageSchema = z.strictObject({
  type: messageTypeSchema,
  payload: z.unknown(),
})

/** Link between the page and the desktop app. */
export interface AppBridge {
  /** True in a normal browser, where nothing is real. */
  isDemo: boolean
  /** Calls the listener with each payload of this type; returns the function that stops it. */
  subscribe(type: AppMessageType, listener: (payload: unknown) => void): () => void
  /** Asks something to the app, which only accepts a fixed list of requests. */
  send(request: unknown): void
}

/** Returns the payload when the message has the expected type. */
export function readPayload(message: unknown, type: AppMessageType): { payload: unknown } | null {
  const result = messageSchema.safeParse(message)
  return result.success && result.data.type === type ? { payload: result.data.payload } : null
}
