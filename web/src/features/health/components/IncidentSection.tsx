import { AppIcon } from '@/shared/ui/AppIcon'
import { ScreenSection } from '@/shared/ui/Screen'
import { formatInstant, INCIDENT_LABELS } from '../lib/healthTexts'
import type { Incident } from '../models/health.model'
import styles from './HealthScreen.module.css'

export function IncidentSection({ incidents }: { incidents: Incident[] }) {
  return (
    <ScreenSection
      title="Pannes des 30 derniers jours"
      intro="Lues dans le journal de Windows. Elles apparaissent aussi sur les courbes de l’historique."
    >
      {incidents.length === 0 ? (
        <p className={styles.ok}>
          <AppIcon name="check" />
          Aucune panne.
        </p>
      ) : (
        <ul className={styles.list}>
          {incidents.map(({ at, kind }, index) => (
            <li key={`${at}:${kind}:${index}`}>
              <span className={styles.incident}>
                <AppIcon name="alert" />
                {INCIDENT_LABELS[kind]}
              </span>
              <time dateTime={at}>{formatInstant(at)}</time>
            </li>
          ))}
        </ul>
      )}
    </ScreenSection>
  )
}
