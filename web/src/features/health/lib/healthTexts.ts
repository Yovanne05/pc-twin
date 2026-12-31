import type { IncidentKind } from '../models/health.model'

export const INCIDENT_LABELS: Record<IncidentKind, string> = {
  UNEXPECTED_SHUTDOWN: 'Arrêt brutal',
  BLUE_SCREEN: 'Écran bleu',
  HARDWARE_ERROR: 'Erreur matérielle',
  DISPLAY_DRIVER_RESET: 'Plantage du pilote graphique',
  DISK_ERROR: 'Erreur de disque',
}

const DATE_FORMAT = new Intl.DateTimeFormat('fr-FR', { dateStyle: 'short', timeStyle: 'short' })

export function formatInstant(at: string): string {
  return DATE_FORMAT.format(new Date(at))
}

/** Above this share, short peaks can go over what the power supply gives. Same limit as the C# rule. */
const TIGHT_PERCENT = 80

export function describePowerSupply(peakWatts: number, supplyWatts: number): string {
  const percent = Math.round((peakWatts / supplyWatts) * 100)
  return percent >= TIGHT_PERCENT
    ? `Soit ${percent}\u00a0% de l’alimentation : la marge est faible.`
    : `Soit ${percent}\u00a0% de l’alimentation : tu as de la marge.`
}
