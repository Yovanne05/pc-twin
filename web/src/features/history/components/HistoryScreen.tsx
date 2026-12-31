import type { ReactNode } from 'react'
import { AppIcon } from '@/shared/ui/AppIcon'
import { cx } from '@/shared/ui/cx'
import { formatInstant, RANGE_LABELS } from '../lib/historyTexts'
import type { HistoryEvent, HistoryRange, HistoryView } from '../models/history.model'
import { CurveTable } from './CurveTable'
import styles from './HistoryScreen.module.css'
import { TemperatureChart } from './TemperatureChart'

const RANGES: HistoryRange[] = ['HOUR', 'DAY', 'MONTH']

interface HistoryScreenProps {
  range: HistoryRange
  history: HistoryView | null
  isLoading: boolean
  /** Crashes to place on the curves. Those of another period are ignored. */
  events: HistoryEvent[]
  onRangeChange: (range: HistoryRange) => void
  /** Shown instead of the curves when there is nothing to draw. */
  empty: ReactNode
}

export function HistoryScreen(props: HistoryScreenProps) {
  const { range, history, isLoading, events, onRangeChange, empty } = props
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
              <TemperatureChart history={history} events={eventsOf(history, events)} />
              <EventList events={eventsOf(history, events)} />
              <CurveTable curves={history.curves} />
            </>
          )}
        </div>
      )}
    </section>
  )
}

function eventsOf({ from, to }: HistoryView, events: HistoryEvent[]): HistoryEvent[] {
  return events.filter(({ at }) => at >= from && at <= to)
}

/** The marks of the chart in words. */
function EventList({ events }: { events: HistoryEvent[] }) {
  if (events.length === 0) return null
  return (
    <ul className={styles.events} aria-label="Pannes de la période">
      {events.map(({ at, label }) => (
        <li key={`${at}:${label}`}>
          <AppIcon name="alert" />
          {formatInstant(at)} : {label}
        </li>
      ))}
    </ul>
  )
}
