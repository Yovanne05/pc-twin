import type { FixKind, FixState } from '../models/fix.model'

/** Which repair answers which rule of the analysis. The other findings need a hand in the PC. */
export const FIX_BY_FINDING: Partial<Record<string, FixKind>> = {
  LOW_REFRESH_RATE: 'REFRESH_RATE',
  POWER_SAVER_PLAN: 'POWER_PLAN',
  STORAGE_ALMOST_FULL: 'TEMPORARY_FILES',
}

export const FIX_LABELS: Record<FixKind, string> = {
  REFRESH_RATE: 'Passer à la fréquence maximale',
  POWER_PLAN: 'Passer en mode équilibré',
  TEMPORARY_FILES: 'Supprimer les fichiers temporaires',
}

/** Asked before a repair that cannot be undone. */
export const FIX_WARNINGS: Partial<Record<FixKind, string>> = {
  TEMPORARY_FILES:
    'Supprime pour de bon tes fichiers temporaires de plus de 7 jours, sur le disque de Windows.',
}

const DONE: Record<FixKind, string> = {
  REFRESH_RATE: 'L’écran est à sa fréquence maximale.',
  POWER_PLAN: 'Windows est en mode équilibré.',
  TEMPORARY_FILES: 'Fichiers temporaires supprimés.',
}

const FAILED: Record<FixKind, string> = {
  REFRESH_RATE: 'L’écran a refusé cette fréquence : rien n’a changé.',
  POWER_PLAN: 'Windows a refusé le changement de mode.',
  TEMPORARY_FILES: 'Le dossier temporaire n’a pas pu être lu.',
}

const SIZE_FORMAT = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 1 })

export function describeFix({ kind, status, freedBytes }: FixState): string | null {
  if (kind === null || status === 'IDLE') return null
  switch (status) {
    case 'RUNNING':
      return 'Réparation en cours…'
    case 'WAITING_FOR_CONFIRMATION':
      return 'L’image est bonne ? Sans réponse, l’écran revient tout seul à l’ancien réglage dans 15 secondes.'
    case 'UNDONE':
      return 'L’ancien réglage est revenu.'
    case 'FAILED':
      return FAILED[kind]
    case 'DONE':
      return freedBytes === null
        ? DONE[kind]
        : `${DONE[kind]} ${SIZE_FORMAT.format(freedBytes / 1_000_000)}\u00a0Mo libérés.`
  }
}
