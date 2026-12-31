import { Screen } from '@/shared/ui/Screen'
import type { HealthState } from '../models/health.model'
import { IncidentSection } from './IncidentSection'
import { PowerSection } from './PowerSection'
import { StartupSection } from './StartupSection'

interface HealthScreenProps {
  health: HealthState | null
  onPowerSupplyChange: (watts: number | null) => void
  onStartupProgramChange: (id: string, isEnabled: boolean) => void
  onOpenStartupSettings: () => void
}

export function HealthScreen(props: HealthScreenProps) {
  const { health, onPowerSupplyChange, onStartupProgramChange, onOpenStartupSettings } = props
  return (
    <Screen label="Santé du PC">
      {health === null ? (
        <p>Lecture en cours…</p>
      ) : (
        <>
          <IncidentSection incidents={health.incidents} />
          <PowerSection
            peakWatts={health.peakWatts}
            supplyWatts={health.powerSupplyWatts}
            onChange={onPowerSupplyChange}
          />
          <StartupSection
            programs={health.startupPrograms}
            onChange={onStartupProgramChange}
            onOpenSettings={onOpenStartupSettings}
          />
        </>
      )}
    </Screen>
  )
}
