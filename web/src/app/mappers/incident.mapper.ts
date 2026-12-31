import { INCIDENT_LABELS } from '@/features/health/lib/healthTexts'
import type { Incident } from '@/features/health/models/health.model'
import type { HistoryEvent } from '@/features/history/models/history.model'

/** A crash next to the curves shows what the PC was doing just before. */
export function toHistoryEvents(incidents: Incident[]): HistoryEvent[] {
  return incidents.map(({ at, kind }) => ({ at: Date.parse(at), label: INCIDENT_LABELS[kind] }))
}
