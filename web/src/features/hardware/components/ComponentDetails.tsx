import type { ComponentView, SensorView } from '../models/hardware.model'
import styles from './ComponentDetails.module.css'

export function ComponentDetails({ component }: { component: ComponentView }) {
  const { hasUnreadSensors, sensorGroups } = component
  return (
    <div className={styles.details}>
      {hasUnreadSensors && (
        <p className={styles.note}>
          Certains capteurs ne sont pas lus. Vérifie que le pilote PawnIO est installé et que le
          service tourne en administrateur.
        </p>
      )}
      {!hasUnreadSensors && sensorGroups.length === 0 && (
        <p className={styles.note}>Aucun capteur lisible.</p>
      )}
      {sensorGroups.map(({ kind, label, main, others }) => (
        <section key={kind}>
          <h3>{label}</h3>
          <SensorTable sensors={main} />
          {others.length > 0 && (
            <details>
              <summary>{others.length} autres mesures</summary>
              <SensorTable sensors={others} />
            </details>
          )}
        </section>
      ))}
    </div>
  )
}

function SensorTable({ sensors }: { sensors: SensorView[] }) {
  return (
    <dl>
      {sensors.map(({ id, name, value }) => (
        <div key={id}>
          <dt>{name}</dt>
          <dd>{value}</dd>
        </div>
      ))}
    </dl>
  )
}
