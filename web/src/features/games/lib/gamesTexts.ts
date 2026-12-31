import type { GameLimit, GameSession, UpgradeAdvice, UpgradeTarget } from '../models/games.model'

const NEEDED_GAMES = 5

const DATE_FORMAT = new Intl.DateTimeFormat('fr-FR', { dateStyle: 'short', timeStyle: 'short' })

const LIMIT_LABELS: Record<GameLimit, string> = {
  GPU: 'Carte graphique',
  CPU: 'Processeur',
  SCREEN: 'Écran (déjà au maximum)',
  UNCLEAR: 'Pas de limite nette',
}

const ADVICE: Record<UpgradeTarget, (advice: UpgradeAdvice) => { title: string; text: string }> = {
  NOT_ENOUGH_GAMES: ({ sessionCount }) => ({
    title: `Encore ${NEEDED_GAMES - sessionCount} partie(s) avant un conseil`,
    text: 'PC Twin attend 5 parties d’au moins 10 minutes pour savoir ce qui limite vraiment tes jeux.',
  }),
  CPU: (advice) => ({
    title: 'Le processeur en premier',
    text: `Il limite ${count(advice)}. Une carte graphique plus puissante n’y changerait presque rien. Baisser la densité de foule ou la distance d’affichage aide déjà.`,
  }),
  GPU: (advice) => ({
    title: 'La carte graphique en premier',
    text: `Elle limite ${count(advice)}. Avant d’acheter, essaie le DLSS ou le FSR et baisse les ombres : le gain est gratuit.`,
  }),
  MEMORY: (advice) => ({
    title: 'Plus de mémoire en premier',
    text: `Elle est presque pleine dans ${count(advice)}. C’est souvent l’achat le moins cher, et il réduit les saccades.`,
  }),
  NOTHING: (advice) => ({
    title: 'Rien à acheter',
    text: `Dans ${count(advice)}, ton PC affiche déjà tout ce que ton écran peut montrer. Monte plutôt la qualité graphique.`,
  }),
  UNCLEAR: ({ sessionCount }) => ({
    title: 'Aucune pièce ne se détache',
    text: `Sur ${sessionCount} parties, la limite change selon le jeu. Changer une seule pièce n’améliorerait pas tout.`,
  }),
}

export function describeAdvice(advice: UpgradeAdvice): { title: string; text: string } {
  return ADVICE[advice.target](advice)
}

function count({ matchingSessions, sessionCount }: UpgradeAdvice): string {
  return `${matchingSessions} parties sur ${sessionCount}`
}

export function describeLimit({ limit, limitPercent }: GameSession): string {
  return limit === 'UNCLEAR'
    ? LIMIT_LABELS.UNCLEAR
    : `${LIMIT_LABELS[limit]}, ${limitPercent}\u00a0% du temps`
}

export function formatInstant(at: string): string {
  return DATE_FORMAT.format(new Date(at))
}

export function formatDuration(minutes: number): string {
  if (minutes < 60) return `${minutes}\u00a0min`
  return `${Math.floor(minutes / 60)}\u00a0h\u00a0${`${minutes % 60}`.padStart(2, '0')}`
}

export function formatFigure(value: number | null, unit = ''): string {
  return value === null ? '–' : `${Math.round(value)}${unit && `\u00a0${unit}`}`
}

/** `+14` or `−3`: only when both sides are known. */
export function formatDifference(before: number | null, after: number | null): string | null {
  if (before === null || after === null) return null
  const difference = Math.round(after) - Math.round(before)
  if (difference === 0) return '='
  return difference > 0 ? `+${difference}` : `−${-difference}`
}
