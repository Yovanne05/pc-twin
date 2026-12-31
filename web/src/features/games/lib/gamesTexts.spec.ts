import { describe, expect, it } from 'vitest'
import type { UpgradeTarget } from '../models/games.model'
import { describeAdvice, formatDifference, formatDuration, formatFigure } from './gamesTexts'

describe('gamesTexts', () => {
  it.each<[UpgradeTarget, string]>([
    ['NOT_ENOUGH_GAMES', 'Encore 2 partie(s) avant un conseil'],
    ['CPU', 'Le processeur en premier'],
    ['GPU', 'La carte graphique en premier'],
    ['MEMORY', 'Plus de mémoire en premier'],
    ['NOTHING', 'Rien à acheter'],
    ['UNCLEAR', 'Aucune pièce ne se détache'],
  ])('explains %s', (target, title) => {
    expect(describeAdvice({ target, matchingSessions: 3, sessionCount: 3 }).title).toBe(title)
  })

  it.each([
    [104, 118, '+14'],
    [86, 79, '−7'],
    [66, 66.2, '='],
    [null, 66, null],
    [66, null, null],
  ])('compares %s and %s', (before, after, expected) => {
    expect(formatDifference(before, after)).toBe(expected)
  })

  it('formats durations and missing figures', () => {
    expect(formatDuration(48)).toBe('48\u00a0min')
    expect(formatDuration(125)).toBe('2\u00a0h\u00a005')
    expect(formatFigure(null, '°C')).toBe('–')
    expect(formatFigure(80.6, '°C')).toBe('81\u00a0°C')
  })
})
