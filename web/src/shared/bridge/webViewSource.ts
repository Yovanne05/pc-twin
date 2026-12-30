import type { MessageSource } from './messageSource'

/** Channel that WebView2 adds to the page when it runs inside the desktop app. */
interface WebViewChannel {
  addEventListener(type: 'message', listener: (event: MessageEvent<unknown>) => void): void
  removeEventListener(type: 'message', listener: (event: MessageEvent<unknown>) => void): void
}

declare global {
  interface Window {
    chrome?: { webview?: WebViewChannel }
  }
}

/** Returns null in a normal browser. */
export function createWebViewSource(): MessageSource | null {
  const channel = window.chrome?.webview
  if (!channel) return null

  return {
    subscribe(listener) {
      const onMessage = (event: MessageEvent<unknown>) => {
        listener(event.data)
      }
      channel.addEventListener('message', onMessage)
      return () => {
        channel.removeEventListener('message', onMessage)
      }
    },
  }
}
