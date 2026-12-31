import { formatCelsius } from '../lib/historyTexts'
import type { CurveView } from '../models/history.model'
import styles from './CurveTable.module.css'

/** Legend of the chart, and its figures for whoever cannot read the curves. */
export function CurveTable({ curves }: { curves: CurveView[] }) {
  return (
    <table className={styles.table}>
      <thead>
        <tr>
          <th scope="col">Composant</th>
          <th scope="col">Minimum</th>
          <th scope="col">Moyenne</th>
          <th scope="col">Pic</th>
        </tr>
      </thead>
      <tbody>
        {curves.map(({ key, name, slot, min, average, max }) => (
          <tr key={key}>
            <th scope="row">
              {slot !== null && <span className={styles.key} data-slot={slot} aria-hidden="true" />}
              {name}
            </th>
            <td>{formatCelsius(min)}</td>
            <td>{formatCelsius(average)}</td>
            <td>{formatCelsius(max)}</td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
