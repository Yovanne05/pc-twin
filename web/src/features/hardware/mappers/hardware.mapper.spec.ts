import { describe, expect, it } from 'vitest'
import { toComponentView } from './hardware.mapper'
import type { ComponentKind, SensorKind } from '../models/hardware.model'

function view(kind: ComponentKind, sensors: [SensorKind, string, number][]) {
  return toComponentView(
    {
      id: 'part',
      name: 'Part',
      kind,
      sensors: sensors.map(([sensorKind, name, value], index) => ({
        id: `${index}`,
        name,
        kind: sensorKind,
        value,
      })),
    },
    [],
  )
}

describe('toComponentView', () => {
  it('treats a temperature stuck at zero as not read', () => {
    const cpu = view('CPU', [['TEMPERATURE', 'Core (Tctl/Tdie)', 0]])

    expect(cpu.temperature).toBeNull()
    expect(cpu.sensorGroups).toEqual([])
    expect(cpu.hasUnreadSensors).toBe(true)
  })

  it('keeps a stopped fan and an idle load, which are real measures', () => {
    const gpu = view('GPU', [
      ['FAN', 'GPU Fan', 0],
      ['LOAD', 'GPU Core', 0],
    ])

    expect(gpu.sensorGroups.map(({ kind }) => kind)).toEqual(['LOAD', 'FAN'])
    expect(gpu.hasUnreadSensors).toBe(false)
  })

  it('puts the total load first and folds the rest', () => {
    const cores = Array.from({ length: 6 }, (_, index): [SensorKind, string, number] => [
      'LOAD',
      `CPU Core #${index + 1}`,
      10,
    ])
    const cpu = view('CPU', [...cores, ['LOAD', 'CPU Total', 42]])

    expect(cpu.load).toEqual({ label: 'Utilisation', percent: 42, value: '42 %' })
    expect(cpu.sensorGroups[0]?.main[0]?.name).toBe('CPU Total')
    expect(cpu.sensorGroups[0]?.others).toHaveLength(3)
  })
})
