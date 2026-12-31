import { describe, expect, it } from 'vitest'
import { toComponentView, toFindingView } from './hardware.mapper'
import type { Finding } from '../dtos/twinState.dto'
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

  it('colors the temperature only for a heat problem', () => {
    const ssd = { id: 'ssd', name: 'SSD', kind: 'STORAGE' as const, sensors: [] }

    expect(toComponentView(ssd, [finding('STORAGE_ALMOST_FULL', 'ssd')]).severity).toBeNull()
    expect(toComponentView(ssd, [finding('HIGH_TEMPERATURE', 'ssd')]).severity).toBe('WARNING')
  })
})

describe('toFindingView', () => {
  // Every code of DiagnosticEngine.CreateDefault() in the C# app.
  it.each([
    'HIGH_TEMPERATURE',
    'STORAGE_ALMOST_FULL',
    'THERMAL_DRIFT',
    'LOW_REFRESH_RATE',
    'LOW_MEMORY_SPEED',
    'RESIZABLE_BAR_OFF',
    'DRIVE_WORN_OUT',
    'DISK_ERRORS',
    'HARDWARE_ERRORS',
    'BLUE_SCREENS',
    'UNEXPECTED_SHUTDOWNS',
    'DISPLAY_DRIVER_RESETS',
    'GPU_SLOWED_BY_HEAT',
    'GPU_SLOWED_BY_POWER_SUPPLY',
    'POWER_SUPPLY_TIGHT',
    'GPU_LINK_REDUCED',
    'POWER_SAVER_PLAN',
  ])('explains %s and gives an advice', (code) => {
    const part = { id: 'part', name: 'Part', kind: 'GPU' as const, sensors: [] }

    const view = toFindingView(finding(code, 'part'), [part])

    expect(view.title).not.toContain(code)
    expect(view.advice).not.toBe('')
  })
})

function finding(code: string, componentId: string): Finding {
  return { code, severity: 'WARNING', componentId, measuredValue: 91, threshold: 90 }
}
