import { AppIcon, type IconName } from '@/shared/ui/AppIcon'
import { cx } from '@/shared/ui/cx'
import type { ComponentView, LoadView } from '../hardware.mapper'
import type { ComponentKind, Severity } from '../twinState.schema'
import { ComponentDetails } from './ComponentDetails'
import styles from './ComponentList.module.css'

const ICONS: Record<ComponentKind, IconName> = {
  CPU: 'cpu',
  GPU: 'gpu',
  MEMORY: 'memory',
  MOTHERBOARD: 'motherboard',
  STORAGE: 'storage',
}

const SEVERITY_CLASSES: Record<Severity, string | undefined> = {
  WARNING: styles.warning,
  CRITICAL: styles.critical,
}

interface ComponentListProps {
  components: ComponentView[]
  selectedId: string | null
  onSelect: (id: string | null) => void
}

export function ComponentList({ components, selectedId, onSelect }: ComponentListProps) {
  return (
    <section aria-labelledby="components-title">
      <h2 id="components-title" className={styles.title}>
        Composants
      </h2>
      <ul className={styles.list}>
        {components.map((component) => {
          const isSelected = component.id === selectedId
          return (
            <li key={component.id} className={cx(styles.card, isSelected && styles.selected)}>
              <button
                type="button"
                className={styles.summary}
                aria-expanded={isSelected}
                onClick={() => onSelect(isSelected ? null : component.id)}
              >
                <AppIcon className={styles.kindIcon} name={ICONS[component.kind]} />
                <span className={styles.names}>
                  <span className={styles.name}>{component.name}</span>
                  <span className={styles.kind}>{component.kindLabel}</span>
                </span>
                {component.temperature !== null && <Temperature component={component} />}
                <AppIcon className={styles.chevron} name="chevron" />
                {component.load && <Load load={component.load} />}
              </button>
              {isSelected && <ComponentDetails component={component} />}
            </li>
          )
        })}
      </ul>
    </section>
  )
}

function Temperature({ component }: { component: ComponentView }) {
  const { severity, temperatureLabel } = component
  return (
    <span className={cx(styles.temperature, severity && SEVERITY_CLASSES[severity])}>
      {severity && <AppIcon name="alert" />}
      {temperatureLabel}
      {severity && <span className="sr-only">, trop chaud</span>}
    </span>
  )
}

function Load({ load }: { load: LoadView }) {
  return (
    <span className={styles.load}>
      <span>{load.label}</span>
      <span className={styles.track} aria-hidden="true">
        <span className={styles.fill} style={{ width: `${load.percent}%` }} />
      </span>
      <span className={styles.loadValue}>{load.value}</span>
    </span>
  )
}
