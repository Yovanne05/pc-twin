import { formatCelsius, formatInstant } from '../lib/historyTexts'
import type { CurvePoint, CurveView } from '../models/history.model'
import styles from './ChartTooltip.module.css'

interface ChartTooltipProps {
  at: number
  readings: { curve: CurveView; point: CurvePoint }[]
  x: number
  /** The pointer is in the right half: the box opens to its left. */
  isOnTheRight: boolean
}

export function ChartTooltip({ at, readings, x, isOnTheRight }: ChartTooltipProps) {
  const translation = isOnTheRight ? 'translateX(calc(-100% - 12px))' : 'translateX(12px)'
  return (
    <div
      className={styles.tooltip}
      style={{ left: `${x}px`, transform: translation }}
      role="status"
    >
      <p>{formatInstant(at)}</p>
      <ul>
        {readings.map(({ curve, point }) => (
          <li key={curve.key}>
            <span className={styles.key} data-slot={curve.slot} aria-hidden="true" />
            <strong>{formatCelsius(point.average)}</strong>
            <span>
              {curve.name}, pic à {formatCelsius(point.max)}
            </span>
          </li>
        ))}
      </ul>
    </div>
  )
}
