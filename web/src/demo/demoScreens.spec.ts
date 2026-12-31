import { describe, expect, it } from 'vitest'
import { gamesStateSchema } from '@/features/games/dtos/games.dto'
import { healthStateSchema } from '@/features/health/dtos/health.dto'
import { createDemoGames } from './demoGames'
import { createDemoHealth } from './demoHealth'

describe('demo screens', () => {
  it('respect the contracts', () => {
    expect(gamesStateSchema.safeParse(createDemoGames(Date.now())).success).toBe(true)
    expect(healthStateSchema.safeParse(createDemoHealth(Date.now())).success).toBe(true)
  })
})
