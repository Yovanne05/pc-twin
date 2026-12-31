import type { ReactNode } from 'react'
import styles from './Screen.module.css'

/** Full page of text and figures, in the place of the 3D view. */
export function Screen({ label, children }: { label: string; children: ReactNode }) {
  return (
    <div className={styles.screen} role="region" aria-label={label}>
      <div className={styles.content}>{children}</div>
    </div>
  )
}

interface ScreenSectionProps {
  title: string
  /** One sentence under the title. */
  intro?: ReactNode
  children: ReactNode
}

export function ScreenSection({ title, intro, children }: ScreenSectionProps) {
  return (
    <section className={styles.section}>
      <h2>{title}</h2>
      {intro && <p className={styles.intro}>{intro}</p>}
      {children}
    </section>
  )
}
