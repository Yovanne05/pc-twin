import { describeLimit, formatDuration, formatFigure, formatInstant } from '../lib/gamesTexts'
import type { GameSession } from '../models/games.model'
import styles from './GamesScreen.module.css'

export function SessionCard({ session }: { session: GameSession }) {
  const { game, startedAt, minutes, backgroundPrograms, wasGpuSlowedByHeat } = session
  const figures = [
    ['Images par seconde', formatFigure(session.framesPerSecond)],
    ['Saccades', formatFigure(session.stutters)],
    ['Pic processeur', formatFigure(session.highestCpuCelsius, '°C')],
    ['Pic carte graphique', formatFigure(session.highestGpuCelsius, '°C')],
  ]
  return (
    <article className={styles.card}>
      <header>
        <h3>{game}</h3>
        <p className={styles.muted}>
          {formatInstant(startedAt)}, {formatDuration(minutes)}
        </p>
      </header>
      <dl className={styles.figures}>
        {figures.map(([label, value]) => (
          <div key={label}>
            <dt>{label}</dt>
            <dd>{value}</dd>
          </div>
        ))}
      </dl>
      <p>
        <span className={styles.muted}>Ce qui limite : </span>
        {describeLimit(session)}
      </p>
      {wasGpuSlowedByHeat && (
        <p className={styles.warning}>La chaleur a ralenti la carte graphique pendant la partie.</p>
      )}
      {backgroundPrograms.length > 0 && (
        <p>
          <span className={styles.muted}>Programmes en fond : </span>
          {backgroundPrograms
            .map(({ name, percent }) => `${name} (${formatFigure(percent, '%')} du processeur)`)
            .join(', ')}
        </p>
      )}
    </article>
  )
}
