import { readPayload, type AppBridge } from './appBridge'

/** Channel that WebView2 adds to the page when it runs inside the desktop app. */
interface WebViewChannel {
  addEventListener(type: 'message', listener: (event: MessageEvent<unknown>) => void): void
  removeEventListener(type: 'message', listener: (event: MessageEvent<unknown>) => void): void
  postMessage(message: unknown): void
}

declare global {
  interface Window {
    chrome?: { webview?: WebViewChannel }
  }
}

/** Returns null in a normal browser. */
export function createWebViewBridge(): AppBridge | null {
  const channel = window.chrome?.webview
  if (!channel) return null

  return {
    isDemo: false,
    subscribe(type, listener) {
      const onMessage = (event: MessageEvent<unknown>) => {
        const message = readPayload(event.data, type)
        if (message) listener(message.payload)
      }
      channel.addEventListener('message', onMessage)
      return () => {
        channel.removeEventListener('message', onMessage)
      }
    },
    send(request) {
      channel.postMessage(request)
    },
  }
}
