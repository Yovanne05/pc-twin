import { useState } from 'react'
import { Button } from '@/shared/ui/Button'
import { cx } from '@/shared/ui/cx'
import { FIX_LABELS, FIX_WARNINGS } from '../lib/fixTexts'
import type { FixKind } from '../models/fix.model'
import styles from './Fixes.module.css'

interface FixButtonProps {
  kind: FixKind
  isDisabled: boolean
  onApply: (kind: FixKind) => void
}

/** Starts a repair, after a question when it cannot be undone. */
export function FixButton({ kind, isDisabled, onApply }: FixButtonProps) {
  const [isAsking, setIsAsking] = useState(false)
  const warning = FIX_WARNINGS[kind]

  if (isAsking) {
    return (
      <div className={cx(styles.offer, styles.question)}>
        <p>{warning}</p>
        <div className={styles.actions}>
          <Button
            icon="check"
            onClick={() => {
              setIsAsking(false)
              onApply(kind)
            }}
          >
            Supprimer
          </Button>
          <Button icon="close" onClick={() => setIsAsking(false)}>
            Annuler
          </Button>
        </div>
      </div>
    )
  }

  return (
    <div className={cx(styles.offer, styles.actions)}>
      <Button
        icon="wrench"
        disabled={isDisabled}
        onClick={() => (warning ? setIsAsking(true) : onApply(kind))}
      >
        {FIX_LABELS[kind]}
      </Button>
    </div>
  )
}
