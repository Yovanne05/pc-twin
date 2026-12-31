import { CHART_MARGIN, type ChartScale } from '../lib/chartScale'
import { formatCelsius, formatTick } from '../lib/historyTexts'
import type { HistoryRange } from '../models/history.model'
import styles from './ChartAxes.module.css'

interface ChartAxesProps {
  scale: ChartScale
  range: HistoryRange
  width: number
  height: number
}

export function ChartAxes({ scale, range, width, height }: ChartAxesProps) {
  const { left, right } = CHART_MARGIN
  return (
    <>
      {scale.heatTicks.map((celsius) => {
        const y = scale.y(celsius)
        return (
          <g key={celsius}>
            <line className={styles.grid} x1={left} x2={width - right} y1={y} y2={y} />
            <text className={styles.heatLabel} x={left - 8} y={y}>
              {formatCelsius(celsius)}
            </text>
          </g>
        )
      })}
      {scale.timeTicks.map((at) => (
        <text key={at} className={styles.timeLabel} x={scale.x(at)} y={height - 8}>
          {formatTick(at, range)}
        </text>
      ))}
    </>
  )
}
