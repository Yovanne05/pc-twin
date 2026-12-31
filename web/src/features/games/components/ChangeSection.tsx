import { Button } from '@/shared/ui/Button'
import { FieldForm } from '@/shared/ui/FieldForm'
import { ScreenSection } from '@/shared/ui/Screen'
import { formatDifference, formatFigure, formatInstant } from '../lib/gamesTexts'
import type { GameComparison, GameFigures, GamesState } from '../models/games.model'
import styles from './GamesScreen.module.css'

const FIGURES = [
  { key: 'framesPerSecond', label: 'Images/s', unit: '' },
  { key: 'cpuCelsius', label: 'Processeur', unit: '°C' },
  { key: 'gpuCelsius', label: 'Carte graphique', unit: '°C' },
] satisfies { key: keyof GameFigures; label: string; unit: string }[]

interface ChangeSectionProps {
  lastChange: GamesState['lastChange']
  comparisons: GameComparison[]
  onMark: (label: string) => void
  onClear: () => void
}

/** Judges a change on the PC with the same games before and after it. */
export function ChangeSection({ lastChange, comparisons, onMark, onClear }: ChangeSectionProps) {
  return (
    <ScreenSection
      title="Avant / après"
      intro="Note ce que tu viens de changer (nettoyage, XMP, nouvelle pièce), puis rejoue aux mêmes jeux."
    >
      {lastChange === null ? (
        <FieldForm
          label="Ce que j’ai changé"
          submitLabel="Comparer à partir de maintenant"
          icon="flag"
          placeholder="Dépoussiérage"
          maxLength={60}
          onSubmit={onMark}
        />
      ) : (
        <>
          <div className={styles.change}>
            <p>
              <strong>{lastChange.label}</strong>, le {formatInstant(lastChange.at)}
            </p>
            <Button icon="close" onClick={onClear}>
              Arrêter la comparaison
            </Button>
          </div>
          {comparisons.length === 0 ? (
            <p className={styles.muted}>
              Rejoue à un jeu déjà présent dans la liste : la comparaison s’affichera ici.
            </p>
          ) : (
            <ComparisonTable comparisons={comparisons} />
          )}
        </>
      )}
    </ScreenSection>
  )
}

function ComparisonTable({ comparisons }: { comparisons: GameComparison[] }) {
  return (
    <div className={styles.scroll}>
      <table className={styles.table}>
        <thead>
          <tr>
            <th scope="col">Jeu</th>
            {FIGURES.map(({ key, label }) => (
              <th key={key} scope="col">
                {label}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {comparisons.map(({ game, before, after }) => (
            <tr key={game}>
              <th scope="row">{game}</th>
              {FIGURES.map(({ key, unit }) => {
                const difference = formatDifference(before[key], after[key])
                return (
                  <td key={key}>
                    {formatFigure(before[key], unit)} → {formatFigure(after[key], unit)}
                    {difference && ' '}
                    {difference && <strong>({difference})</strong>}
                  </td>
                )
              })}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
