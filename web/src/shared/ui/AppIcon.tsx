import styles from './AppIcon.module.css'
import { cx } from './cx'

/** Outline icons on a 24 × 24 grid. Always decorative: the text next to them carries the meaning. */
const PATHS = {
  cpu: 'M7 5h10a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2ZM9.5 9.5h5v5h-5ZM9 2v3M15 2v3M9 19v3M15 19v3M2 9h3M2 15h3M19 9h3M19 15h3',
  gpu: 'M3 4v16M3 7h17a1 1 0 0 1 1 1v8a1 1 0 0 1-1 1H3M7 17v2.5h6V17M9 9.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5ZM16 9.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5Z',
  memory: 'M3 7h18v3.5a1.5 1.5 0 0 0 0 3V17H3v-3.5a1.5 1.5 0 0 0 0-3ZM8 10v4M12 10v4M16 10v4',
  motherboard:
    'M5 3h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2ZM7 7h5v5H7ZM16 7v5M7 16h10',
  storage: 'M4 13h16l-2.5-8h-11ZM4 13v5a1 1 0 0 0 1 1h14a1 1 0 0 0 1-1v-5M8 16h.01M12 16h4',
  alert: 'M12 4 2.8 20h18.4ZM12 10v4.5M12 17.2v.01',
  check: 'M12 3a9 9 0 1 0 0 18 9 9 0 0 0 0-18ZM8.5 12l2.5 2.5 4.5-5',
  chevron: 'M6 9l6 6 6-6',
  explode: 'M9 9 4 4M4 8V4h4M15 9l5-5M16 4h4v4M9 15l-5 5M4 16v4h4M15 15l5 5M20 16v4h-4',
  assemble: 'M4 4l5 5M9 5v4H5M20 4l-5 5M15 5v4h4M4 20l5-5M5 15h4v4M20 20l-5-5M19 15h-4v4',
  center: 'M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8ZM12 2v4M12 18v4M2 12h4M18 12h4',
  plug: 'M9 3v5M15 3v5M6 8h12v3a6 6 0 0 1-12 0ZM12 17v4',
  settings:
    'M4 7h9M17 7h3M4 17h3M11 17h9M15 4.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5ZM9 14.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5Z',
  history: 'M4 4v16h16M7 15l4-5 3 3 5-7',
  cube: 'M12 3l8 4.5v9L12 21l-8-4.5v-9ZM4 7.5l8 4.5 8-4.5M12 12v9',
  idea: 'M9 17a6 6 0 1 1 6 0v1.5H9ZM10 21.5h4',
  download: 'M12 4v11M7 10.5l5 5 5-5M5 20h14',
  game: 'M7 8h10a5 5 0 0 1 5 5v1.5a2.5 2.5 0 0 1-4.6 1.4L16 14H8l-1.4 1.9A2.5 2.5 0 0 1 2 14.5V13a5 5 0 0 1 5-5ZM7 10v3M5.5 11.5h3M16 10.5v.01M18 12.5v.01',
  health: 'M3 12h4l2.5-6 4 12 2.5-6h5',
  wrench:
    'M14.5 6.5a4 4 0 0 1 5-3.5l-2.5 2.5 1.5 1.5L21 4.5a4 4 0 0 1-5.5 5L7 18a2 2 0 0 1-3-3l8.5-8.5Z',
  undo: 'M9 7 4 12l5 5M4 12h10a6 6 0 0 1 6 6',
  close: 'M6 6l12 12M18 6 6 18',
  flag: 'M5 21V4M5 4h12l-2.5 4L17 12H5',
  open: 'M14 4h6v6M20 4l-9 9M18 14v5a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h5',
  back: 'M19 12H5M11 6l-6 6 6 6',
} as const

export type IconName = keyof typeof PATHS

export function AppIcon({ name, className }: { name: IconName; className?: string | undefined }) {
  return (
    <svg className={cx(styles.icon, className)} viewBox="0 0 24 24" aria-hidden="true">
      <path d={PATHS[name]} />
    </svg>
  )
}
