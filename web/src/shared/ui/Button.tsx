import type { ComponentProps } from 'react'
import { AppIcon, type IconName } from './AppIcon'
import styles from './Button.module.css'

interface ButtonProps extends Omit<ComponentProps<'button'>, 'className'> {
  icon: IconName
}

export function Button({ icon, children, type = 'button', ...props }: ButtonProps) {
  return (
    <button type={type} className={styles.button} {...props}>
      <AppIcon name={icon} />
      {children}
    </button>
  )
}
