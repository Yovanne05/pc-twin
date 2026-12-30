import { useMemo, useRef, useState } from 'react'
import { useTwinState } from '@/features/hardware/hooks/useTwinState'
import { HeatLegend } from '@/features/scene/components/HeatLegend'
import { TwinSceneView, type TwinSceneHandle } from '@/features/scene/components/TwinSceneView'
import { SettingsPanel } from '@/features/settings/components/SettingsPanel'
import { useSettings } from '@/features/settings/hooks/useSettings'
import { UpdateNotice } from '@/features/updates/components/UpdateNotice'
import { useUpdate } from '@/features/updates/hooks/useUpdate'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { Button } from '@/shared/ui/Button'
import { ErrorBoundary } from '@/shared/ui/ErrorBoundary'
import styles from './App.module.css'
import { MeasuresPanel } from './components/MeasuresPanel'
import { StatusBadge } from './components/StatusBadge'
import { toPartViews } from './mappers/part.mapper'

export function App({ bridge }: { bridge: AppBridge }) {
  const twin = useTwinState(bridge)
  const { settings, change } = useSettings(bridge)
  const { update, install } = useUpdate(bridge)
  const [isExploded, setIsExploded] = useState(false)
  const [isSettingsOpen, setIsSettingsOpen] = useState(false)
  const sceneRef = useRef<TwinSceneHandle>(null)
  const { components, selected, select } = twin
  const parts = useMemo(() => toPartViews(components), [components])

  return (
    <div className={styles.layout}>
      <main className={styles.stage}>
        <ErrorBoundary fallback={<SceneFallback />}>
          <TwinSceneView
            ref={sceneRef}
            parts={parts}
            selectedKind={selected?.kind ?? null}
            isExploded={isExploded}
            onPick={(kind) => select(components.find((item) => item.kind === kind)?.id ?? null)}
          />
        </ErrorBoundary>
        <header className={styles.toolbar}>
          <h1>PC Twin</h1>
          <StatusBadge status={twin.status} isDemo={bridge.isDemo} />
          <Button
            icon="settings"
            aria-expanded={isSettingsOpen}
            onClick={() => setIsSettingsOpen(!isSettingsOpen)}
          >
            Réglages
          </Button>
        </header>
        <footer className={styles.controls}>
          <HeatLegend />
          <div className={styles.actions}>
            <Button icon="center" onClick={() => sceneRef.current?.resetView()}>
              Recentrer
            </Button>
            <Button
              icon={isExploded ? 'assemble' : 'explode'}
              onClick={() => setIsExploded(!isExploded)}
            >
              {isExploded ? 'Remonter le PC' : 'Éclater la vue'}
            </Button>
          </div>
        </footer>
      </main>

      <aside className={styles.panel} aria-label={isSettingsOpen ? 'Réglages' : 'Mesures'}>
        <UpdateNotice update={update} onInstall={install} />
        {isSettingsOpen ? (
          <SettingsPanel
            settings={settings}
            onChange={change}
            onClose={() => setIsSettingsOpen(false)}
          />
        ) : (
          <MeasuresPanel twin={twin} />
        )}
      </aside>
    </div>
  )
}

function SceneFallback() {
  return (
    <p className={styles.sceneFallback} role="status">
      La vue 3D n’est pas disponible sur ce PC. Les mesures restent visibles dans la liste.
    </p>
  )
}
