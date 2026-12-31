import { HistoryScreen } from '@/features/history/components/HistoryScreen'
import { useHistory } from '@/features/history/hooks/useHistory'
import type { HistoryEvent } from '@/features/history/models/history.model'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { Button } from '@/shared/ui/Button'
import styles from './HistoryStage.module.css'

interface HistoryStageProps {
  bridge: AppBridge
  isRecording: boolean
  events: HistoryEvent[]
  onOpenSettings: () => void
}

/** The curves, or what to do to get some. */
export function HistoryStage(props: HistoryStageProps) {
  const { bridge, isRecording, events, onOpenSettings } = props
  const { range, setRange, history, isLoading } = useHistory(bridge)
  return (
    <HistoryScreen
      range={range}
      history={history}
      isLoading={isLoading}
      events={events}
      onRangeChange={setRange}
      empty={
        <div className={styles.empty}>
          {isRecording ? (
            <p>Aucune mesure sur cette période. La première arrive après une minute.</p>
          ) : (
            <>
              <p>L’historique est désactivé : aucune mesure n’est enregistrée.</p>
              <Button icon="settings" onClick={onOpenSettings}>
                Ouvrir les réglages
              </Button>
            </>
          )}
        </div>
      }
    />
  )
}
