import { describe, expect, it } from 'vitest'
// Same file as the C# contract test.
import fixture from '../../../../../tests/fixtures/temperature-history.json'
import { temperatureHistorySchema, type TemperatureHistory } from '../dtos/history.dto'
import { toHistoryView } from './history.mapper'

const history = temperatureHistorySchema.parse(fixture)

function withKinds(...kinds: TemperatureHistory['series'][number]['componentKind'][]) {
  const [model] = history.series
  if (!model) throw new Error('The fixture is empty')
  return {
    ...history,
    series: kinds.map((componentKind, index) => ({
      ...model,
      componentKind,
      componentName: `Component ${index}`,
    })),
  }
}

describe('toHistoryView', () => {
  it('sums up the curve of each component', () => {
    const [cpu] = toHistoryView(history).curves

    expect(cpu).toMatchObject({ name: 'AMD Ryzen 5 5600', min: 48, average: 53.5, max: 71.3 })
  })

  it('keeps the color of a component whatever else is recorded', () => {
    const slots = (view: TemperatureHistory) => toHistoryView(view).curves.map(({ slot }) => slot)

    expect(slots(withKinds('CPU', 'GPU', 'STORAGE'))).toEqual([1, 2, 4])
    expect(slots(withKinds('STORAGE'))).toEqual([4])
    expect(slots(withKinds('CPU', 'STORAGE', 'STORAGE', 'STORAGE'))).toEqual([1, 4, 2, 3])
  })

  it('never uses the same color twice', () => {
    const kinds = Array.from({ length: 7 }, () => 'STORAGE' as const)

    const slots = toHistoryView(withKinds(...kinds)).curves.map(({ slot }) => slot)

    expect(slots).toEqual([4, 1, 2, 3, 5, null, null])
  })
})
