import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { App } from '@/app/App'
import { createDemoBridge } from '@/demo/demoBridge'
import { createWebViewBridge } from '@/shared/bridge/webViewBridge'
import '@/shared/styles/tokens.css'
import '@/shared/styles/base.css'

const container = document.getElementById('app')
if (!container) throw new Error('Missing #app element')

createRoot(container).render(
  <StrictMode>
    <App bridge={createWebViewBridge() ?? createDemoBridge()} />
  </StrictMode>,
)
