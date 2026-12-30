import type { ComponentProps } from 'react'
import { AppIcon, type IconName } from './AppIcon'
import styles from './Button.module.css'

interface ButtonProps extends Omit<ComponentProps<'button'>, 'type' | 'className'> {
  icon: IconName
}

export function Button({ icon, children, ...props }: ButtonProps) {
  return (
    <button type="button" className={styles.button} {...props}>
      <AppIcon name={icon} />
      {children}
    </button>
  )
}
