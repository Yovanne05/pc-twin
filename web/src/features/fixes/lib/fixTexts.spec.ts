import { describe, expect, it } from 'vitest'
import type { FixKind } from '../models/fix.model'
import { describeFix } from './fixTexts'

describe('describeFix', () => {
  it('says nothing before the first repair', () => {
    expect(describeFix({ kind: null, status: 'IDLE', canUndo: false, freedBytes: null })).toBeNull()
  })

  it.each<FixKind>(['REFRESH_RATE', 'POWER_PLAN', 'TEMPORARY_FILES'])(
    'tells a success from a failure for %s',
    (kind) => {
      const describe = (status: 'DONE' | 'FAILED') =>
        describeFix({ kind, status, canUndo: false, freedBytes: null })
      expect(describe('DONE')).toBeTruthy()
      expect(describe('FAILED')).not.toBe(describe('DONE'))
    },
  )

  it('gives the freed size', () => {
    const fix = { kind: 'TEMPORARY_FILES', status: 'DONE', canUndo: false } as const
    expect(describeFix({ ...fix, freedBytes: 1_500_000 })).toContain('1,5\u00a0Mo')
  })
})
