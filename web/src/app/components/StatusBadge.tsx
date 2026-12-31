import type { TwinStatus } from '@/features/hardware/models/hardware.model'
import { cx } from '@/shared/ui/cx'
import styles from './StatusBadge.module.css'

const LABELS: Record<TwinStatus, string> = {
  waiting: 'Connexion…',
  connected: 'En direct',
  disconnected: 'Capteurs arrêtés',
  incompatible: 'Versions incompatibles',
}

export function StatusBadge({ status, isDemo }: { status: TwinStatus; isDemo: boolean }) {
  return (
    <p className={cx(styles.badge, styles[isDemo ? 'demo' : status])} role="status">
      <span>{isDemo ? 'Données de démonstration' : LABELS[status]}</span>
    </p>
  )
}
