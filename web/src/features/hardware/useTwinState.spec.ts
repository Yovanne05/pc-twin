import { effectScope } from 'vue'
import { describe, expect, it, vi } from 'vitest'
import type { MessageSource } from '@/shared/bridge/messageSource'
// Same file as the C# contract test.
import fixture from '../../../../tests/fixtures/twin-state.json'
import { createDemoState } from './demoSource'
import { twinStateSchema } from './twinState.schema'
import { useTwinState } from './useTwinState'

const disconnected = { status: 'DISCONNECTED', snapshot: null, findings: [] }

function setup() {
  let send: (message: unknown) => void = () => undefined
  const stop = vi.fn()
  const source: MessageSource = {
    subscribe(listener) {
      send = listener
      return stop
    },
  }
  const scope = effectScope()
  const twin = scope.run(() => useTwinState(source))
  if (!twin) throw new Error('scope is inactive')
  return {
    twin,
    scope,
    stop,
    send: (message: unknown) => {
      send(message)
    },
  }
}

describe('useTwinState', () => {
  it('waits until the first message', () => {
    const { twin } = setup()

    expect(twin.status.value).toBe('waiting')
    expect(twin.components.value).toEqual([])
  })

  it('exposes the components and findings of the message sent by the app', () => {
    const { twin, send } = setup()

    send(fixture)

    expect(twin.status.value).toBe('connected')
    expect(
      twin.components.value.map(({ kindLabel, temperatureLabel, severity }) => [
        kindLabel,
        temperatureLabel,
        severity,
      ]),
    ).toEqual([
      ['Processeur', '89 °C', 'WARNING'],
      ['Carte mère', '–', null],
    ])
    expect(twin.findings.value[0]?.title).toBe('Processeur à 89 °C (seuil 85 °C)')
  })

  it('clears the measures when the service stops, instead of showing stale values', () => {
    const { twin, send } = setup()
    send(fixture)
    twin.select('/amdcpu/0')

    send(disconnected)

    expect(twin.status.value).toBe('disconnected')
    expect(twin.components.value).toEqual([])
    expect(twin.selected.value).toBeNull()
  })

  it('reports a message it cannot read, then recovers', () => {
    const { twin, send } = setup()

    send({ ...disconnected, surprise: true })
    expect(twin.status.value).toBe('incompatible')

    send(disconnected)
    expect(twin.status.value).toBe('disconnected')
  })

  it('shows a finding whose code is unknown', () => {
    const { twin, send } = setup()
    const demo = createDemoState(0)

    send({
      ...demo,
      findings: [
        {
          code: 'NEW_RULE',
          severity: 'CRITICAL',
          componentId: 'demo/CPU',
          measuredValue: 1,
          threshold: 0,
        },
      ],
    })

    expect(twin.findings.value[0]?.title).toContain('NEW_RULE')
  })

  it('stops listening with its scope', () => {
    const { scope, stop } = setup()

    scope.stop()

    expect(stop).toHaveBeenCalledOnce()
  })
})

describe('demo source', () => {
  it('respects the contract', () => {
    for (let tick = 0; tick < 60; tick++) {
      expect(twinStateSchema.safeParse(createDemoState(tick)).success).toBe(true)
    }
  })
})
