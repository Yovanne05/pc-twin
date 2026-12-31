import { Button } from '@/shared/ui/Button'
import { describeFix } from '../lib/fixTexts'
import type { FixState } from '../models/fix.model'
import styles from './Fixes.module.css'

interface FixNoticeProps {
  fix: FixState
  onConfirm: () => void
  onUndo: () => void
}

/** Result of the last repair. Shows nothing before the first one. */
export function FixNotice({ fix, onConfirm, onUndo }: FixNoticeProps) {
  const text = describeFix(fix)
  if (text === null) return null
  return (
    <section className={styles.notice} aria-label="Réparation">
      <p role="status">{text}</p>
      <div className={styles.actions}>
        {fix.status === 'WAITING_FOR_CONFIRMATION' && (
          <Button icon="check" onClick={onConfirm}>
            Garder ce réglage
          </Button>
        )}
        {fix.canUndo && (
          <Button icon="undo" onClick={onUndo}>
            Revenir en arrière
          </Button>
        )}
      </div>
    </section>
  )
}
