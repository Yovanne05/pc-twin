import { describe, expect, it } from 'vitest'
import type { CurveView, HistoryView } from '../models/history.model'
import { CHART_MARGIN, createScale, findNearest, toLinePath } from './chartScale'

const MINUTE = 60_000
const { top, bottom } = CHART_MARGIN
const WIDTH = 600
const HEIGHT = top + 100 + bottom

function createView(range: HistoryView['range'], from: Date, minutes: number): HistoryView {
  const start = from.getTime()
  const curve: CurveView = {
    key: 'cpu',
    name: 'CPU',
    kind: 'CPU',
    slot: 1,
    points: [
      { at: start, average: 45, max: 50 },
      { at: start + MINUTE, average: 65, max: 90 },
      { at: start + 30 * MINUTE, average: 55, max: 56 },
    ],
    min: 45,
    average: 55,
    max: 90,
  }
  return { range, from: start, to: start + minutes * MINUTE, step: MINUTE, curves: [curve] }
}

describe('chart scale', () => {
  const view = createView('HOUR', new Date(2026, 11, 30, 17, 4), 60)
  const scale = createScale(view, view.curves, WIDTH, HEIGHT)

  it('puts the ticks on round values around the curves', () => {
    expect(scale.heatTicks).toEqual([40, 50, 60, 70])
    expect(scale.timeTicks.map((at) => new Date(at).getMinutes())).toEqual([10, 20, 30, 40, 50, 0])
    expect([scale.y(70), scale.y(40)]).toEqual([top, top + 100])
  })

  it('starts the days of a month at midnight, even when the clock changes', () => {
    const month = createView('MONTH', new Date(2026, 9, 5, 12), 30 * 24 * 60)

    const ticks = createScale(month, month.curves, WIDTH, HEIGHT).timeTicks

    expect(ticks.length).toBe(6)
    expect(ticks.every((at) => new Date(at).getHours() === 0)).toBe(true)
  })

  it('stops the line while the PC was off, and still shows an isolated point', () => {
    const path = toLinePath(view.curves[0]?.points ?? [], view.step, scale)

    expect(path.match(/M/g)).toHaveLength(2)
    expect(path.endsWith('h0')).toBe(true)
  })
})

describe('findNearest', () => {
  it('finds the closest measure, or nothing without measures', () => {
    expect(findNearest([10, 20, 40], 28)).toBe(20)
    expect(findNearest([], 28)).toBeNull()
  })
})
