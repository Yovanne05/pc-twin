import { act, renderHook } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { createFakeBridge } from '@/test/fakeBridge'
// Same file as the C# contract test.
import fixture from '../../../../tests/fixtures/twin-state.json'
import { createDemoState } from './demoState'
import { twinStateSchema } from './twinState.schema'
import { useTwinState } from './useTwinState'

const disconnected = { status: 'DISCONNECTED', snapshot: null, findings: [] }

function setup() {
  const fake = createFakeBridge()
  const { result, unmount } = renderHook(() => useTwinState(fake.bridge))
  return {
    twin: result,
    unmount,
    listeners: fake.listeners,
    send: (state: unknown) => fake.receive('TWIN_STATE', state),
  }
}

describe('useTwinState', () => {
  it('waits until the first message', () => {
    const { twin } = setup()

    expect(twin.current.status).toBe('waiting')
    expect(twin.current.components).toEqual([])
  })

  it('exposes the components and findings of the message sent by the app', () => {
    const { twin, send } = setup()

    send(fixture)

    expect(twin.current.status).toBe('connected')
    expect(
      twin.current.components.map(({ kindLabel, temperatureLabel, severity }) => [
        kindLabel,
        temperatureLabel,
        severity,
      ]),
    ).toEqual([
      ['Processeur', '89 °C', 'WARNING'],
      ['Carte mère', '–', null],
    ])
    expect(twin.current.findings[0]?.title).toBe('Processeur à 89 °C (seuil 85 °C)')
  })

  it('clears the measures when the service stops, instead of showing stale values', () => {
    const { twin, send } = setup()
    send(fixture)
    act(() => twin.current.select('/amdcpu/0'))
    expect(twin.current.selected?.kind).toBe('CPU')

    send(disconnected)

    expect(twin.current.status).toBe('disconnected')
    expect(twin.current.components).toEqual([])
    expect(twin.current.selected).toBeNull()
  })

  it('reports a message it cannot read, then recovers', () => {
    const { twin, send } = setup()

    send({ ...disconnected, surprise: true })
    expect(twin.current.status).toBe('incompatible')

    send(disconnected)
    expect(twin.current.status).toBe('disconnected')
  })

  it('shows a finding whose code is unknown', () => {
    const { twin, send } = setup()
    const finding = {
      severity: 'CRITICAL',
      componentId: 'demo/CPU',
      measuredValue: 1,
      threshold: 0,
    }

    send({ ...createDemoState(0), findings: [{ ...finding, code: 'NEW_RULE' }] })

    expect(twin.current.findings[0]?.title).toContain('NEW_RULE')
  })

  it('stops listening when the page is closed', () => {
    const { unmount, listeners } = setup()

    unmount()

    expect(listeners.size).toBe(0)
  })
})

describe('demo state', () => {
  it('respects the contract', () => {
    for (let tick = 0; tick < 60; tick++) {
      expect(twinStateSchema.safeParse(createDemoState(tick)).success).toBe(true)
    }
  })
})
