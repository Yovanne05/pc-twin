import { AppIcon, type IconName } from '@/shared/ui/AppIcon'
import styles from './StageTabs.module.css'

export type Stage = 'SCENE' | 'HISTORY' | 'GAMES' | 'HEALTH'

const STAGES: { stage: Stage; label: string; icon: IconName }[] = [
  { stage: 'SCENE', label: 'Vue 3D', icon: 'cube' },
  { stage: 'HISTORY', label: 'Historique', icon: 'history' },
  { stage: 'GAMES', label: 'Jeux', icon: 'game' },
  { stage: 'HEALTH', label: 'Santé', icon: 'health' },
]

export function StageTabs({
  current,
  onChange,
}: {
  current: Stage
  onChange: (stage: Stage) => void
}) {
  return (
    <nav className={styles.tabs} aria-label="Écrans">
      {STAGES.map(({ stage, label, icon }) => (
        <button
          key={stage}
          type="button"
          aria-current={stage === current ? 'page' : undefined}
          onClick={() => onChange(stage)}
        >
          <AppIcon name={icon} />
          {label}
        </button>
      ))}
    </nav>
  )
}
