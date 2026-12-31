import { useState } from 'react'
import { useFixes } from '@/features/fixes/hooks/useFixes'
import { useTwinState } from '@/features/hardware/hooks/useTwinState'
import { SettingsPanel } from '@/features/settings/components/SettingsPanel'
import { useSettings } from '@/features/settings/hooks/useSettings'
import { UpdateNotice } from '@/features/updates/components/UpdateNotice'
import { useUpdate } from '@/features/updates/hooks/useUpdate'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { Button } from '@/shared/ui/Button'
import styles from './App.module.css'
import { MeasuresPanel } from './components/MeasuresPanel'
import { StageTabs, type Stage } from './components/StageTabs'
import { StageView } from './components/StageView'
import { StatusBadge } from './components/StatusBadge'

export function App({ bridge }: { bridge: AppBridge }) {
  const twin = useTwinState(bridge)
  const { settings, change, changeHeatAlert } = useSettings(bridge)
  const { update, install } = useUpdate(bridge)
  const fixes = useFixes(bridge)
  const [stage, setStage] = useState<Stage>('SCENE')
  const [isSettingsOpen, setIsSettingsOpen] = useState(false)

  return (
    <div className={styles.layout}>
      <main className={styles.stage}>
        <StageView
          stage={stage}
          bridge={bridge}
          twin={twin}
          settings={settings}
          onOpenSettings={() => setIsSettingsOpen(true)}
        />
        <header className={styles.toolbar} data-over={stage === 'SCENE' ? 'scene' : 'text'}>
          <h1>PC Twin</h1>
          <StatusBadge status={twin.status} isDemo={bridge.isDemo} />
          <div className={styles.actions}>
            <StageTabs current={stage} onChange={setStage} />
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
          <MeasuresPanel twin={twin} fixes={fixes} />
        )}
      </aside>
    </div>
  )
}
