import type { GameSession, GamesState } from '@/features/games/models/games.model'

const DAY = 86_400_000

/** Made-up games, with a processor that holds the graphics card back. */
export function createDemoGames(now: number): GamesState {
  const createSession = (daysAgo: number, changes: Partial<GameSession>): GameSession => ({
    game: 'Course de démo',
    startedAt: new Date(now - daysAgo * DAY).toISOString(),
    minutes: 48,
    limit: 'CPU',
    limitPercent: 82,
    framesPerSecond: 118,
    stutters: 6,
    cpuLoad: 71,
    gpuLoad: 78,
    highestCpuCelsius: 79,
    highestGpuCelsius: 66,
    highestMemoryLoad: 62,
    wasGpuSlowedByHeat: false,
    backgroundPrograms: [],
    ...changes,
  })
  return {
    currentGame: null,
    sessions: [
      createSession(0.2, {}),
      createSession(1, {
        game: 'Aventure de démo',
        minutes: 95,
        limit: 'GPU',
        limitPercent: 91,
        framesPerSecond: 74,
        stutters: 21,
        wasGpuSlowedByHeat: true,
        backgroundPrograms: [{ name: 'navigateur', percent: 6.4 }],
      }),
      createSession(4, { framesPerSecond: 104, highestCpuCelsius: 86 }),
    ],
    advice: { target: 'CPU', matchingSessions: 5, sessionCount: 7 },
    lastChange: { at: new Date(now - 2 * DAY).toISOString(), label: 'Dépoussiérage' },
    comparisons: [
      {
        game: 'Course de démo',
        before: { sessionCount: 1, framesPerSecond: 104, cpuCelsius: 86, gpuCelsius: 66 },
        after: { sessionCount: 1, framesPerSecond: 118, cpuCelsius: 79, gpuCelsius: 66 },
      },
    ],
  }
}
