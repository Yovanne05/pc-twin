import type { CurvePoint, CurveView, HistoryRange, HistoryView } from '../models/history.model'

const MINUTE = 60_000
const HOUR = 60 * MINUTE
const DAY = 24 * HOUR

const TIME_TICKS: Record<HistoryRange, number> = {
  HOUR: 10 * MINUTE,
  DAY: 4 * HOUR,
  MONTH: 5 * DAY,
}

export interface ChartScale {
  x: (at: number) => number
  y: (celsius: number) => number
  timeTicks: number[]
  heatTicks: number[]
}

/** Room for the labels around the curves. */
export const CHART_MARGIN = { top: 12, right: 24, bottom: 28, left: 56 }

export function createScale(
  history: HistoryView,
  curves: CurveView[],
  width: number,
  height: number,
): ChartScale {
  const { top, right, bottom, left } = CHART_MARGIN
  const plotWidth = Math.max(0, width - left - right)
  const plotHeight = Math.max(0, height - top - bottom)
  const averages = curves.flatMap((curve) => curve.points.map((point) => point.average))
  const lowest = Math.floor((Math.min(...averages) - 2) / 10) * 10
  const highest = Math.ceil((Math.max(...averages) + 2) / 10) * 10
  const { from, to } = history
  return {
    x: (at) => left + ((at - from) / (to - from)) * plotWidth,
    y: (celsius) => top + ((highest - celsius) / (highest - lowest)) * plotHeight,
    timeTicks: createTimeTicks(history),
    heatTicks: steps(lowest, highest, highest - lowest > 60 ? 20 : 10),
  }
}

/** On round local times: 14:10, 14:20… or midnight. */
function createTimeTicks({ range, from, to }: HistoryView): number[] {
  if (range === 'MONTH') {
    // Days are counted by the calendar: one of them lasts 23 or 25 hours twice a year.
    const day = new Date(from)
    day.setHours(24, 0, 0, 0)
    const ticks: number[] = []
    for (; day.getTime() <= to; day.setDate(day.getDate() + TIME_TICKS.MONTH / DAY)) {
      ticks.push(day.getTime())
    }
    return ticks
  }

  const every = TIME_TICKS[range]
  const offset = new Date(from).getTimezoneOffset() * MINUTE
  return steps(Math.ceil((from - offset) / every) * every + offset, to, every)
}

function steps(first: number, last: number, every: number): number[] {
  return Array.from(
    { length: Math.max(0, Math.floor((last - first) / every) + 1) },
    (_, index) => first + index * every,
  )
}

/** The line stops where the PC was off, instead of inventing a slope. */
export function toLinePath(points: CurvePoint[], step: number, scale: ChartScale): string {
  return points
    .map((point, index) => {
      const previous = points[index - 1]
      const isStart = !previous || point.at - previous.at > step * 1.5
      const position = `${scale.x(point.at).toFixed(1)} ${scale.y(point.average).toFixed(1)}`
      // The empty segment makes an isolated point visible, thanks to the round caps.
      return isStart ? `M${position}h0` : `L${position}`
    })
    .join('')
}

/** Every instant that has at least one measure, in order. */
export function listInstants(curves: CurveView[]): number[] {
  return [...new Set(curves.flatMap((curve) => curve.points.map((point) => point.at)))].sort(
    (a, b) => a - b,
  )
}

export function findNearest(instants: number[], at: number): number | null {
  return instants.reduce<number | null>(
    (best, instant) =>
      best === null || Math.abs(instant - at) < Math.abs(best - at) ? instant : best,
    null,
  )
}
