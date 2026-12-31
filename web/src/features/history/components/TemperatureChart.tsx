import { useMemo, useState, type KeyboardEvent, type PointerEvent } from 'react'
import {
  CHART_MARGIN,
  createScale,
  findNearest,
  listInstants,
  toLinePath,
  type ChartScale,
} from '../lib/chartScale'
import { RANGE_LABELS } from '../lib/historyTexts'
import type { CurveView, HistoryEvent, HistoryView } from '../models/history.model'
import { ChartAxes } from './ChartAxes'
import { ChartTooltip } from './ChartTooltip'
import styles from './TemperatureChart.module.css'
import { useElementSize } from '../hooks/useElementSize'

interface TemperatureChartProps {
  history: HistoryView
  events: HistoryEvent[]
}

export function TemperatureChart({ history, events }: TemperatureChartProps) {
  const [ref, { width, height }] = useElementSize()
  const [hoveredAt, setHoveredAt] = useState<number | null>(null)
  const curves = useMemo(() => history.curves.filter(({ slot }) => slot !== null), [history])
  const instants = useMemo(() => listInstants(curves), [curves])
  const scale = useMemo(
    () => createScale(history, curves, width, height),
    [history, curves, width, height],
  )

  function onPointerMove(event: PointerEvent<SVGSVGElement>) {
    const x = event.clientX - event.currentTarget.getBoundingClientRect().left
    const share = (x - CHART_MARGIN.left) / (width - CHART_MARGIN.left - CHART_MARGIN.right)
    setHoveredAt(findNearest(instants, history.from + share * (history.to - history.from)))
  }

  function onKeyDown(event: KeyboardEvent) {
    const move = { ArrowLeft: -1, ArrowRight: 1 }[event.key]
    if (move === undefined) return
    event.preventDefault()
    const last = instants.length - 1
    const current = hoveredAt === null ? last : instants.indexOf(hoveredAt) + move
    setHoveredAt(instants[Math.min(last, Math.max(0, current))] ?? null)
  }

  return (
    <div ref={ref} className={styles.chart}>
      <svg
        width={width}
        height={height}
        role="img"
        aria-label={`Courbes de température sur ${RANGE_LABELS[history.range]}. Les flèches gauche et droite lisent chaque mesure.`}
        tabIndex={0}
        onPointerMove={onPointerMove}
        onPointerLeave={() => setHoveredAt(null)}
        onKeyDown={onKeyDown}
        onBlur={() => setHoveredAt(null)}
      >
        <ChartAxes scale={scale} range={history.range} width={width} height={height} />
        <EventMarks events={events} scale={scale} height={height} />
        {hoveredAt !== null && (
          <line
            className={styles.crosshair}
            x1={scale.x(hoveredAt)}
            x2={scale.x(hoveredAt)}
            y1={CHART_MARGIN.top}
            y2={height - CHART_MARGIN.bottom}
          />
        )}
        {curves.map((curve) => (
          <path
            key={curve.key}
            className={styles.line}
            data-slot={curve.slot}
            d={toLinePath(curve.points, history.step, scale)}
          />
        ))}
        {hoveredAt !== null &&
          readAt(curves, hoveredAt).map(({ curve, point }) => (
            <circle
              key={curve.key}
              className={styles.marker}
              data-slot={curve.slot}
              cx={scale.x(hoveredAt)}
              cy={scale.y(point.average)}
              r={4}
            />
          ))}
      </svg>
      {hoveredAt !== null && (
        <ChartTooltip
          at={hoveredAt}
          readings={readAt(curves, hoveredAt)}
          x={scale.x(hoveredAt)}
          isOnTheRight={scale.x(hoveredAt) > width / 2}
        />
      )}
    </div>
  )
}

interface EventMarksProps {
  events: HistoryEvent[]
  scale: ChartScale
  height: number
}

function EventMarks({ events, scale, height }: EventMarksProps) {
  return events.map(({ at, label }) => (
    <line
      key={`${at}:${label}`}
      className={styles.event}
      x1={scale.x(at)}
      x2={scale.x(at)}
      y1={CHART_MARGIN.top}
      y2={height - CHART_MARGIN.bottom}
    />
  ))
}

function readAt(curves: CurveView[], at: number) {
  return curves.flatMap((curve) => {
    const point = curve.points.find((candidate) => candidate.at === at)
    return point ? [{ curve, point }] : []
  })
}
