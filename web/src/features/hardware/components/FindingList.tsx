import type { ReactNode } from 'react'
import { AppIcon, type IconName } from '@/shared/ui/AppIcon'
import { cx } from '@/shared/ui/cx'
import type { ComponentView, FindingView, Severity } from '../models/hardware.model'
import styles from './FindingList.module.css'

const LOOKS: Record<Severity, { label: string; icon: IconName; className: string | undefined }> = {
  INFO: { label: 'Conseil', icon: 'idea', className: styles.info },
  WARNING: { label: 'Attention', icon: 'alert', className: styles.warning },
  CRITICAL: { label: 'Critique', icon: 'alert', className: styles.critical },
}

interface FindingListProps {
  findings: FindingView[]
  components: ComponentView[]
  onSelect: (componentId: string) => void
  /** Button shown under a finding, when the app can repair it. */
  renderAction?: (finding: FindingView) => ReactNode
}

export function FindingList(props: FindingListProps) {
  const { findings, components, onSelect, renderAction } = props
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
              {renderAction?.(finding)}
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
      <CardBody title="Tout va bien" advice="Aucun problème détecté." />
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
  const { label, icon, className } = LOOKS[finding.severity]
  return (
    <button
      type="button"
      className={cx(styles.card, className)}
      onClick={() => onSelect(finding.componentId)}
    >
      <AppIcon name={icon} />
      <CardBody title={label} advice={finding.advice}>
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
