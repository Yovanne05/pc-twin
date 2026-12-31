import { GamesScreen } from '@/features/games/components/GamesScreen'
import type { useGames } from '@/features/games/hooks/useGames'
import { Button } from '@/shared/ui/Button'
import styles from './GamesStage.module.css'

interface GamesStageProps {
  viewModel: ReturnType<typeof useGames>
  isCountingFrames: boolean
  onOpenSettings: () => void
}

/** The games, with a way to turn on the images per second. */
export function GamesStage({ viewModel, isCountingFrames, onOpenSettings }: GamesStageProps) {
  return (
    <GamesScreen
      games={viewModel.games}
      frameRateHint={
        !isCountingFrames && (
          <div className={styles.hint}>
            <p>
              Les images par seconde et les saccades ne sont pas mesurées : c’est un réglage à
              activer.
            </p>
            <Button icon="settings" onClick={onOpenSettings}>
              Ouvrir les réglages
            </Button>
          </div>
        )
      }
      onMarkChange={viewModel.markChange}
      onClearChange={viewModel.clearChange}
    />
  )
}
