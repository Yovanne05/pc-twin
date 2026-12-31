import type { ComponentKind } from '@/features/hardware/models/hardware.model'
import type { TemperatureHistory, TemperatureSeries } from '../dtos/history.dto'
import type { CurveView, HistoryView } from '../models/history.model'

const SLOTS = [1, 2, 3, 4, 5]

/** Fixed, so that the processor keeps its color whatever else is recorded. */
const SLOT_BY_KIND: Partial<Record<ComponentKind, number>> = {
  CPU: 1,
  GPU: 2,
  MEMORY: 3,
  STORAGE: 4,
}

export function toHistoryView(history: TemperatureHistory): HistoryView {
  const slots = assignSlots(history.series)
  return {
    range: history.range,
    from: Date.parse(history.from),
    to: Date.parse(history.to),
    step: history.stepSeconds * 1000,
    curves: history.series.map((series, index) => toCurveView(series, slots[index] ?? null)),
  }
}

/** The first component of each kind takes its own color, the next ones take what is left. */
function assignSlots(series: TemperatureSeries[]): (number | null)[] {
  const slots = series.map(({ componentKind }, index) => {
    const isFirst = series.findIndex((other) => other.componentKind === componentKind) === index
    return isFirst ? (SLOT_BY_KIND[componentKind] ?? null) : null
  })
  const free = SLOTS.filter((slot) => !slots.includes(slot))
  return slots.map((slot) => slot ?? free.shift() ?? null)
}

function toCurveView(series: TemperatureSeries, slot: number | null): CurveView {
  const points = series.points.map(({ at, average, max }) => ({ at: Date.parse(at), average, max }))
  const averages = points.map((point) => point.average)
  return {
    key: `${series.componentKind}:${series.componentName}`,
    name: series.componentName,
    kind: series.componentKind,
    slot,
    points,
    min: Math.min(...averages),
    average: averages.reduce((sum, value) => sum + value, 0) / averages.length,
    max: Math.max(...points.map((point) => point.max)),
  }
}
