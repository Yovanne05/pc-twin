import { describe, expect, it } from 'vitest'
import { twinStateSchema } from '@/features/hardware/dtos/twinState.dto'
import { createDemoState } from './demoState'

describe('demo state', () => {
  it('respects the contract', () => {
    for (let tick = 0; tick < 60; tick++) {
      expect(twinStateSchema.safeParse(createDemoState(tick)).success).toBe(true)
    }
  })
})
