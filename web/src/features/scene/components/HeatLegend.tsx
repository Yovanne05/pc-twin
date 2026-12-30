import { HEAT_STOPS } from '../engine/heatColor'
import styles from './HeatLegend.module.css'

const COLDEST = HEAT_STOPS[0].celsius
const HOTTEST = HEAT_STOPS[3].celsius
const GRADIENT = `linear-gradient(to right, ${HEAT_STOPS.map(
  ({ celsius, hex }) => `${hex} ${((celsius - COLDEST) / (HOTTEST - COLDEST)) * 100}%`,
).join(', ')})`

export function HeatLegend() {
  return (
    <div className={styles.legend}>
      <span>{COLDEST} °C</span>
      <span className={styles.scale} style={{ background: GRADIENT }} aria-hidden="true" />
      <span>{HOTTEST} °C</span>
    </div>
  )
}
