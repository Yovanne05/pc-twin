import { act } from '@testing-library/react'
import { vi } from 'vitest'
import type { AppBridge, AppMessageType } from '@/shared/bridge/appBridge'

/** Desktop app under the control of a test. */
export function createFakeBridge() {
  const listeners = new Map<AppMessageType, (payload: unknown) => void>()
  const send = vi.fn()
  const bridge: AppBridge = {
    isDemo: false,
    subscribe(type, listener) {
      listeners.set(type, listener)
      return () => listeners.delete(type)
    },
    send,
  }
  return {
    bridge,
    send,
    listeners,
    receive: (type: AppMessageType, payload: unknown) => {
      act(() => listeners.get(type)?.(payload))
    },
  }
}
