import type { ReactNode } from 'react'
import { AppIcon } from '@/shared/ui/AppIcon'
import { Screen, ScreenSection } from '@/shared/ui/Screen'
import { describeAdvice } from '../lib/gamesTexts'
import type { GamesState } from '../models/games.model'
import { ChangeSection } from './ChangeSection'
import styles from './GamesScreen.module.css'
import { SessionCard } from './SessionCard'

interface GamesScreenProps {
  games: GamesState | null
  /** Shown when the images per second are not counted. */
  frameRateHint: ReactNode
  onMarkChange: (label: string) => void
  onClearChange: () => void
}

export function GamesScreen({
  games,
  frameRateHint,
  onMarkChange,
  onClearChange,
}: GamesScreenProps) {
  if (games === null) {
    return (
      <Screen label="Jeux">
        <p>Lecture des parties…</p>
      </Screen>
    )
  }

  const { currentGame, sessions, advice, lastChange, comparisons } = games
  const { title, text } = describeAdvice(advice)
  return (
    <Screen label="Jeux">
      {currentGame !== null && (
        <p className={styles.current} role="status">
          <AppIcon name="game" />
          <span>
            En jeu : <strong>{currentGame}</strong>. Le bilan arrive à la fin de la partie.
          </span>
        </p>
      )}
      <ScreenSection title="Quoi changer dans ton PC ?">
        <div className={styles.advice}>
          <h3>{title}</h3>
          <p>{text}</p>
        </div>
      </ScreenSection>
      <ScreenSection title="Dernières parties">
        {frameRateHint}
        {sessions.length === 0 ? (
          <p className={styles.muted}>
            Aucune partie pour l’instant. Un jeu en plein écran pendant plus de 5 minutes apparaît
            ici, si PC Twin est ouvert, même réduit.
          </p>
        ) : (
          <ul className={styles.sessions}>
            {sessions.map((session) => (
              <li key={`${session.startedAt}:${session.game}`}>
                <SessionCard session={session} />
              </li>
            ))}
          </ul>
        )}
      </ScreenSection>
      <ChangeSection
        lastChange={lastChange}
        comparisons={comparisons}
        onMark={onMarkChange}
        onClear={onClearChange}
      />
    </Screen>
  )
}
