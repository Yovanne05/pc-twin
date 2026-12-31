export type GameLimit = 'UNCLEAR' | 'GPU' | 'CPU' | 'SCREEN'
export type UpgradeTarget = 'NOT_ENOUGH_GAMES' | 'UNCLEAR' | 'MEMORY' | 'CPU' | 'GPU' | 'NOTHING'

export interface GameSession {
  game: string
  startedAt: string
  minutes: number
  limit: GameLimit
  /** Share of the time spent on this limit, 0 to 100. */
  limitPercent: number
  /** Null when the images were not counted. */
  framesPerSecond: number | null
  stutters: number | null
  cpuLoad: number | null
  gpuLoad: number | null
  highestCpuCelsius: number | null
  highestGpuCelsius: number | null
  highestMemoryLoad: number | null
  wasGpuSlowedByHeat: boolean
  backgroundPrograms: { name: string; percent: number }[]
}

export interface UpgradeAdvice {
  target: UpgradeTarget
  /** Games that support the advice, out of `sessionCount`. */
  matchingSessions: number
  sessionCount: number
}

export interface GameFigures {
  sessionCount: number
  framesPerSecond: number | null
  cpuCelsius: number | null
  gpuCelsius: number | null
}

export interface GameComparison {
  game: string
  before: GameFigures
  after: GameFigures
}

export interface GamesState {
  currentGame: string | null
  /** Most recent first. */
  sessions: GameSession[]
  advice: UpgradeAdvice
  /** Change that the user wants to judge. */
  lastChange: { at: string; label: string } | null
  comparisons: GameComparison[]
}
