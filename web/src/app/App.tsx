import { useMemo, useRef, useState } from 'react'
import { ComponentList } from '@/features/hardware/components/ComponentList'
import { FindingList } from '@/features/hardware/components/FindingList'
import { useTwinState } from '@/features/hardware/useTwinState'
import { HeatLegend } from '@/features/scene/HeatLegend'
import { TwinSceneView, type TwinSceneHandle } from '@/features/scene/TwinSceneView'
import { SettingsPanel } from '@/features/settings/SettingsPanel'
import { useSettings } from '@/features/settings/useSettings'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { AppIcon } from '@/shared/ui/AppIcon'
import { ErrorBoundary } from '@/shared/ui/ErrorBoundary'
import styles from './App.module.css'
import { EmptyState } from './EmptyState'
import { toPartViews } from './partViews'
import { StatusBadge } from './StatusBadge'

export function App({ bridge }: { bridge: AppBridge }) {
  const { status, components, findings, selected, select } = useTwinState(bridge)
  const { settings, change } = useSettings(bridge)
  const [isExploded, setIsExploded] = useState(false)
  const [isSettingsOpen, setIsSettingsOpen] = useState(false)
  const sceneRef = useRef<TwinSceneHandle>(null)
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
          <StatusBadge status={status} isDemo={bridge.isDemo} />
          <button
            type="button"
            className={styles.button}
            aria-expanded={isSettingsOpen}
            onClick={() => setIsSettingsOpen(!isSettingsOpen)}
          >
            <AppIcon name="settings" />
            Réglages
          </button>
        </header>
        <footer className={styles.controls}>
          <HeatLegend />
          <div className={styles.actions}>
            <button
              type="button"
              className={styles.button}
              onClick={() => sceneRef.current?.resetView()}
            >
              <AppIcon name="center" />
              Recentrer
            </button>
            <button
              type="button"
              className={styles.button}
              onClick={() => setIsExploded(!isExploded)}
            >
              <AppIcon name={isExploded ? 'assemble' : 'explode'} />
              {isExploded ? 'Remonter le PC' : 'Éclater la vue'}
            </button>
          </div>
        </footer>
      </main>

      <aside className={styles.panel} aria-label={isSettingsOpen ? 'Réglages' : 'Mesures'}>
        {isSettingsOpen ? (
          <SettingsPanel
            settings={settings}
            onChange={change}
            onClose={() => setIsSettingsOpen(false)}
          />
        ) : components.length === 0 ? (
          <EmptyState status={status} />
        ) : (
          <>
            <FindingList findings={findings} components={components} onSelect={select} />
            <ComponentList
              components={components}
              selectedId={selected?.id ?? null}
              onSelect={select}
            />
          </>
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
