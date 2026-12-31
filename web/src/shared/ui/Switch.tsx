import styles from './Switch.module.css'

interface SwitchProps {
  /** Id of the element that names the switch. */
  labelledBy: string
  describedBy?: string
  isOn: boolean
  isDisabled?: boolean
  onChange: (isOn: boolean) => void
}

export function Switch(props: SwitchProps) {
  const { labelledBy, describedBy, isOn, isDisabled = false, onChange } = props
  return (
    <button
      type="button"
      role="switch"
      className={styles.switch}
      aria-checked={isOn}
      aria-labelledby={labelledBy}
      aria-describedby={describedBy}
      disabled={isDisabled}
      onClick={() => onChange(!isOn)}
    >
      <span className={styles.stateLabel}>{isOn ? 'Activé' : 'Désactivé'}</span>
      <span className={styles.track} aria-hidden="true" />
    </button>
  )
}
