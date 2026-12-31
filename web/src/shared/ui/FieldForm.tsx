import { useId, useState, type ComponentProps } from 'react'
import { Button } from './Button'
import styles from './Field.module.css'
import type { IconName } from './AppIcon'

interface FieldFormProps extends Pick<
  ComponentProps<'input'>,
  'type' | 'min' | 'max' | 'maxLength' | 'placeholder'
> {
  label: string
  submitLabel: string
  icon: IconName
  initialValue?: string
  onSubmit: (value: string) => void
}

/** One value to fill in and its button. The browser checks the limits given by the props. */
export function FieldForm(props: FieldFormProps) {
  const { label, submitLabel, icon, initialValue = '', onSubmit, ...input } = props
  const id = useId()
  const [value, setValue] = useState(initialValue)
  return (
    <form
      className={styles.form}
      onSubmit={(event) => {
        event.preventDefault()
        onSubmit(value.trim())
      }}
    >
      <label className={styles.field} htmlFor={id}>
        {label}
        <input
          id={id}
          required
          value={value}
          onChange={(event) => setValue(event.target.value)}
          {...input}
        />
      </label>
      <Button type="submit" icon={icon} disabled={value.trim() === ''}>
        {submitLabel}
      </Button>
    </form>
  )
}
