import type { HistoryRange } from '../models/history.model'

export const RANGE_LABELS: Record<HistoryRange, string> = {
  HOUR: '1 heure',
  DAY: '1 jour',
  MONTH: '1 mois',
}

const TIME = new Intl.DateTimeFormat('fr-FR', { hour: '2-digit', minute: '2-digit' })
const DAY = new Intl.DateTimeFormat('fr-FR', { day: '2-digit', month: '2-digit' })
const DAY_AND_TIME = new Intl.DateTimeFormat('fr-FR', { dateStyle: 'short', timeStyle: 'short' })

export function formatTick(at: number, range: HistoryRange): string {
  return (range === 'MONTH' ? DAY : TIME).format(at)
}

export function formatInstant(at: number): string {
  return DAY_AND_TIME.format(at)
}

export function formatCelsius(value: number): string {
  return `${value.toFixed(0)} °C`
}
