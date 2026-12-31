import type { ReactNode } from 'react'
import { cx } from '@/shared/ui/cx'
import { RANGE_LABELS } from '../lib/historyTexts'
import type { HistoryRange, HistoryView } from '../models/history.model'
import { CurveTable } from './CurveTable'
import styles from './HistoryScreen.module.css'
import { TemperatureChart } from './TemperatureChart'

const RANGES: HistoryRange[] = ['HOUR', 'DAY', 'MONTH']

interface HistoryScreenProps {
  range: HistoryRange
  history: HistoryView | null
  isLoading: boolean
  onRangeChange: (range: HistoryRange) => void
  /** Shown instead of the curves when there is nothing to draw. */
  empty: ReactNode
}

export function HistoryScreen(props: HistoryScreenProps) {
  const { range, history, isLoading, onRangeChange, empty } = props
  return (
    <section className={styles.screen} aria-labelledby="history-title">
      <header className={styles.header}>
        <h2 id="history-title">Températures</h2>
        <div className={styles.ranges} role="group" aria-label="Période">
          {RANGES.map((item) => (
            <button
              key={item}
              type="button"
              aria-pressed={item === range}
              onClick={() => onRangeChange(item)}
            >
              {RANGE_LABELS[item]}
            </button>
          ))}
        </div>
      </header>
      {history === null ? (
        <p className={styles.note}>Lecture de l’historique…</p>
      ) : (
        <div className={cx(styles.content, isLoading && styles.loading)} aria-busy={isLoading}>
          {history.curves.length === 0 ? (
            empty
          ) : (
            <>
              <TemperatureChart history={history} />
              <CurveTable curves={history.curves} />
            </>
          )}
        </div>
      )}
    </section>
  )
}
