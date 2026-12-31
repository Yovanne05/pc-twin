import type { TemperatureHistory } from '@/features/history/dtos/history.dto'
import type { HistoryRange } from '@/features/history/models/history.model'
import type { ComponentKind } from '@/features/hardware/models/hardware.model'

const MINUTE = 60_000
const PERIODS: Record<HistoryRange, { duration: number; step: number }> = {
  HOUR: { duration: 60 * MINUTE, step: MINUTE },
  DAY: { duration: 24 * 60 * MINUTE, step: 10 * MINUTE },
  MONTH: { duration: 30 * 24 * 60 * MINUTE, step: 120 * MINUTE },
}

/** Made-up curves: idle, then a game, with the PC off for a while. */
export function createDemoHistory(range: HistoryRange, now: number): TemperatureHistory {
  const { duration, step } = PERIODS[range]
  const from = Math.floor((now - duration) / step) * step
  const shares = Array.from({ length: Math.floor((now - from) / step) + 1 }, (_, index) => index)
    .map((index) => (index * step) / duration)
    .filter((share) => share < 0.3 || share > 0.42)

  const createSeries = (kind: ComponentKind, name: string, idle: number, heat: number) => ({
    componentName: name,
    componentKind: kind,
    points: shares.map((share) => {
      const load = share > 0.5 && share < 0.85 ? 1 : 0.15
      const average = idle + heat * load + Math.sin(share * 90 + idle) * 2
      return { at: new Date(from + share * duration).toISOString(), average, max: average + 5 }
    }),
  })

  return {
    range,
    from: new Date(from).toISOString(),
    to: new Date(now).toISOString(),
    stepSeconds: step / 1000,
    series: [
      createSeries('CPU', 'Processeur de démo', 42, 40),
      createSeries('GPU', 'Carte graphique de démo', 35, 32),
      createSeries('STORAGE', 'SSD de démo', 38, 10),
    ] as TemperatureHistory['series'],
  }
}
