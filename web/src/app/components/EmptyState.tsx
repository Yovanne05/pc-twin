import type { TwinStatus } from '@/features/hardware/models/hardware.model'
import { AppIcon } from '@/shared/ui/AppIcon'
import styles from './EmptyState.module.css'

const MESSAGES: Record<TwinStatus, { title: string; help: string }> = {
  waiting: { title: 'Connexion aux capteurs', help: 'Les mesures arrivent dans un instant.' },
  connected: { title: 'Aucun composant détecté', help: 'Le service répond, mais ne lit rien.' },
  disconnected: {
    title: 'Capteurs arrêtés',
    help: 'Le service de capteurs ne répond pas. Redémarre le PC, ou réinstalle PC Twin si ça continue.',
  },
  incompatible: {
    title: 'Versions incompatibles',
    help: 'L’application et le service ne sont pas à la même version. Réinstalle PC Twin.',
  },
}

export function EmptyState({ status }: { status: TwinStatus }) {
  const { title, help } = MESSAGES[status]
  return (
    <div className={styles.empty}>
      <AppIcon name="plug" />
      <h2>{title}</h2>
      <p>{help}</p>
    </div>
  )
}
