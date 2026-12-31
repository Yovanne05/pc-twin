import { describe, expect, it } from 'vitest'
import { temperatureHistorySchema } from '@/features/history/dtos/history.dto'
import { createDemoHistory } from './demoHistory'

describe('demo history', () => {
  it.each(['HOUR', 'DAY', 'MONTH'] as const)('respects the contract for %s', (range) => {
    const result = temperatureHistorySchema.safeParse(createDemoHistory(range, Date.now()))

    expect(result.success).toBe(true)
  })
})
