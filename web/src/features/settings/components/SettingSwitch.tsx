import { useId, type ReactNode } from 'react'
import styles from './SettingSwitch.module.css'

interface SettingSwitchProps {
  title: string
  description: string
  isOn: boolean
  isDisabled: boolean
  onChange: (isOn: boolean) => void
  /** Current state of the feature, under the description. */
  children?: ReactNode
}

/** One feature that can be turned on or off. */
export function SettingSwitch(props: SettingSwitchProps) {
  const { title, description, isOn, isDisabled, onChange, children } = props
  const id = useId()
  return (
    <section className={styles.card}>
      <h3 id={`${id}-title`}>{title}</h3>
      <button
        type="button"
        role="switch"
        className={styles.switch}
        aria-checked={isOn}
        aria-labelledby={`${id}-title`}
        aria-describedby={`${id}-description`}
        disabled={isDisabled}
        onClick={() => onChange(!isOn)}
      >
        <span className={styles.stateLabel}>{isOn ? 'Activé' : 'Désactivé'}</span>
        <span className={styles.track} aria-hidden="true" />
      </button>
      <div className={styles.body}>
        <p id={`${id}-description`}>{description}</p>
        {children}
      </div>
    </section>
  )
}
