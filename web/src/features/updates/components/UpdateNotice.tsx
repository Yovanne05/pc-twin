import { Button } from '@/shared/ui/Button'
import type { UpdateState, UpdateStatus } from '../models/update.model'
import styles from './UpdateNotice.module.css'

const MESSAGES: Record<Exclude<UpdateStatus, 'NONE'>, string> = {
  AVAILABLE: 'PC Twin se ferme, se met à jour, puis se rouvre. Tes réglages sont gardés.',
  INSTALLING: 'Valide la demande de Windows, puis patiente pendant le téléchargement.',
  CANCELLED: 'Autorisation refusée : rien n’a changé.',
  FAILED: 'La mise à jour a échoué. Vérifie ta connexion, puis réessaie.',
}

interface UpdateNoticeProps {
  update: UpdateState
  onInstall: () => void
}

/** Shows nothing when there is no update. */
export function UpdateNotice({ update, onInstall }: UpdateNoticeProps) {
  const { status, version } = update
  if (status === 'NONE') return null
  return (
    <section className={styles.notice} aria-labelledby="update-title">
      <h2 id="update-title">Version {version} disponible</h2>
      <p role="status">{MESSAGES[status]}</p>
      <Button icon="download" disabled={status === 'INSTALLING'} onClick={onInstall}>
        {status === 'INSTALLING' ? 'Mise à jour…' : 'Mettre à jour'}
      </Button>
    </section>
  )
}
