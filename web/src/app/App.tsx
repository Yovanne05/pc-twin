import { useState } from 'react'
import { useTwinState } from '@/features/hardware/hooks/useTwinState'
import { SettingsPanel } from '@/features/settings/components/SettingsPanel'
import { useSettings } from '@/features/settings/hooks/useSettings'
import { UpdateNotice } from '@/features/updates/components/UpdateNotice'
import { useUpdate } from '@/features/updates/hooks/useUpdate'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { Button } from '@/shared/ui/Button'
import styles from './App.module.css'
import { HistoryStage } from './components/HistoryStage'
import { MeasuresPanel } from './components/MeasuresPanel'
import { SceneStage } from './components/SceneStage'
import { StatusBadge } from './components/StatusBadge'

export function App({ bridge }: { bridge: AppBridge }) {
  const twin = useTwinState(bridge)
  const { settings, change, changeHeatAlert } = useSettings(bridge)
  const { update, install } = useUpdate(bridge)
  const [isHistoryOpen, setIsHistoryOpen] = useState(false)
  const [isSettingsOpen, setIsSettingsOpen] = useState(false)

  return (
    <div className={styles.layout}>
      <main className={styles.stage}>
        {isHistoryOpen ? (
          <HistoryStage
            bridge={bridge}
            isRecording={settings?.history.isEnabled ?? false}
            onOpenSettings={() => setIsSettingsOpen(true)}
          />
        ) : (
          <SceneStage
            components={twin.components}
            selected={twin.selected}
            onSelect={twin.select}
          />
        )}
        <header className={styles.toolbar}>
          <h1>PC Twin</h1>
          <StatusBadge status={twin.status} isDemo={bridge.isDemo} />
          <div className={styles.actions}>
            <Button
              icon={isHistoryOpen ? 'cube' : 'history'}
              onClick={() => setIsHistoryOpen(!isHistoryOpen)}
            >
              {isHistoryOpen ? 'Vue 3D' : 'Historique'}
            </Button>
            <Button
              icon="settings"
              aria-expanded={isSettingsOpen}
              onClick={() => setIsSettingsOpen(!isSettingsOpen)}
            >
              Réglages
            </Button>
          </div>
        </header>
      </main>

      <aside className={styles.panel} aria-label={isSettingsOpen ? 'Réglages' : 'Mesures'}>
        <UpdateNotice update={update} onInstall={install} />
        {isSettingsOpen ? (
          <SettingsPanel
            settings={settings}
            onChange={change}
            onHeatAlertChange={changeHeatAlert}
            onClose={() => setIsSettingsOpen(false)}
          />
        ) : (
          <MeasuresPanel twin={twin} />
        )}
      </aside>
    </div>
  )
}
