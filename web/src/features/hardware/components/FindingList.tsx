import type { ReactNode } from 'react'
import { AppIcon } from '@/shared/ui/AppIcon'
import { cx } from '@/shared/ui/cx'
import type { ComponentView, FindingView } from '../models/hardware.model'
import styles from './FindingList.module.css'

interface FindingListProps {
  findings: FindingView[]
  components: ComponentView[]
  onSelect: (componentId: string) => void
}

export function FindingList({ findings, components, onSelect }: FindingListProps) {
  return (
    <section aria-labelledby="findings-title">
      <h2 id="findings-title" className={styles.title}>
        Analyse
      </h2>
      {findings.length === 0 ? (
        <Verdict components={components} />
      ) : (
        <ul className={styles.list}>
          {findings.map((finding) => (
            <li key={finding.key}>
              <FindingCard finding={finding} onSelect={onSelect} />
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}

function Verdict({ components }: { components: ComponentView[] }) {
  // "No problem" would be a lie about a part whose temperature is not read.
  const isCpuUnread = components.some(
    ({ kind, temperature }) => kind === 'CPU' && temperature === null,
  )
  return isCpuUnread ? (
    <p className={cx(styles.card, styles.warning)}>
      <AppIcon name="alert" />
      <CardBody title="Analyse incomplète" advice="La température du processeur n’est pas lue." />
    </p>
  ) : (
    <p className={cx(styles.card, styles.ok)}>
      <AppIcon name="check" />
      <CardBody title="Tout va bien" advice="Aucun problème de température détecté." />
    </p>
  )
}

function FindingCard({
  finding,
  onSelect,
}: {
  finding: FindingView
  onSelect: (componentId: string) => void
}) {
  const isCritical = finding.severity === 'CRITICAL'
  return (
    <button
      type="button"
      className={cx(styles.card, isCritical ? styles.critical : styles.warning)}
      onClick={() => onSelect(finding.componentId)}
    >
      <AppIcon name="alert" />
      <CardBody title={isCritical ? 'Critique' : 'Attention'} advice={finding.advice}>
        {finding.title}
      </CardBody>
    </button>
  )
}

function CardBody({
  title,
  advice,
  children,
}: {
  title: string
  advice: string
  children?: ReactNode
}) {
  return (
    <span className={styles.body}>
      <strong>{title}</strong>
      {children && <span>{children}</span>}
      {advice && <span className={styles.advice}>{advice}</span>}
    </span>
  )
}
