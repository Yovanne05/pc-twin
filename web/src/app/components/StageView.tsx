import { useMemo } from 'react'
import { useGames } from '@/features/games/hooks/useGames'
import type { useTwinState } from '@/features/hardware/hooks/useTwinState'
import { HealthScreen } from '@/features/health/components/HealthScreen'
import { useHealth } from '@/features/health/hooks/useHealth'
import type { SettingsState } from '@/features/settings/models/settings.model'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { toHistoryEvents } from '../mappers/incident.mapper'
import { GamesStage } from './GamesStage'
import { HistoryStage } from './HistoryStage'
import { SceneStage } from './SceneStage'
import type { Stage } from './StageTabs'

interface StageViewProps {
  stage: Stage
  bridge: AppBridge
  twin: ReturnType<typeof useTwinState>
  settings: SettingsState | null
  onOpenSettings: () => void
}

/** The screen chosen by the user. It always listens to the app: a message is only sent on a change. */
export function StageView({ stage, bridge, twin, settings, onOpenSettings }: StageViewProps) {
  const games = useGames(bridge)
  const health = useHealth(bridge)
  const incidents = health.health?.incidents
  const events = useMemo(() => toHistoryEvents(incidents ?? []), [incidents])

  switch (stage) {
    case 'SCENE':
      return (
        <SceneStage components={twin.components} selected={twin.selected} onSelect={twin.select} />
      )
    case 'HISTORY':
      return (
        <HistoryStage
          bridge={bridge}
          isRecording={settings?.history.isEnabled ?? false}
          events={events}
          onOpenSettings={onOpenSettings}
        />
      )
    case 'GAMES':
      return (
        <GamesStage
          viewModel={games}
          isCountingFrames={settings?.isFrameRateEnabled ?? false}
          onOpenSettings={onOpenSettings}
        />
      )
    case 'HEALTH':
      return (
        <HealthScreen
          health={health.health}
          onPowerSupplyChange={health.setPowerSupply}
          onStartupProgramChange={health.setStartupProgram}
          onOpenStartupSettings={health.openStartupSettings}
        />
      )
  }
}
