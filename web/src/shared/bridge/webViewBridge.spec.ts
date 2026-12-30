import { afterEach, describe, expect, it, vi } from 'vitest'
import { createWebViewBridge } from './webViewBridge'

function setup() {
  const channel = Object.assign(new EventTarget(), { postMessage: vi.fn() })
  vi.stubGlobal('chrome', { webview: channel })
  const bridge = createWebViewBridge()
  if (!bridge) throw new Error('bridge expected')
  const receive = (data: unknown) => channel.dispatchEvent(new MessageEvent('message', { data }))
  return { bridge, channel, receive }
}

describe('createWebViewBridge', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('returns null in a normal browser', () => {
    expect(createWebViewBridge()).toBeNull()
  })

  it('gives each listener the messages of its type only', () => {
    const { bridge, receive } = setup()
    const listener = vi.fn()
    bridge.subscribe('SETTINGS', listener)

    receive({ type: 'TWIN_STATE', payload: 1 })
    receive({ type: 'SETTINGS', payload: 2, extra: true })
    receive('not a message')
    receive({ type: 'SETTINGS', payload: 3 })

    expect(listener.mock.calls).toEqual([[3]])
  })

  it('stops listening', () => {
    const { bridge, receive } = setup()
    const listener = vi.fn()

    bridge.subscribe('SETTINGS', listener)()
    receive({ type: 'SETTINGS', payload: 1 })

    expect(listener).not.toHaveBeenCalled()
  })
})
