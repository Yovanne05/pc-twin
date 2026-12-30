import { Color } from 'three'

const NEUTRAL = new Color('#7d8695')

/** Cold to hot. Values in between are blended. */
export const HEAT_STOPS = [
  { celsius: 30, hex: '#3b82c4' },
  { celsius: 55, hex: '#4fae7b' },
  { celsius: 75, hex: '#e2a63b' },
  { celsius: 95, hex: '#d9412f' },
] as const

const COLORS = HEAT_STOPS.map(({ celsius, hex }) => ({ celsius, color: new Color(hex) }))

export function heatColor(celsius: number | null): Color {
  if (celsius === null) return NEUTRAL.clone()

  // Strictly below: on a stop, the blend ratio is 0 and gives its exact color, without rounding.
  const upper = COLORS.findIndex((stop) => celsius < stop.celsius)
  const to = COLORS.at(upper)
  if (!to) return NEUTRAL.clone()
  const from = COLORS[upper - 1]
  // Below the first stop, or from the last one on (-1, so `to` is the last stop).
  if (!from) return to.color.clone()

  const ratio = (celsius - from.celsius) / (to.celsius - from.celsius)
  return from.color.clone().lerp(to.color, ratio)
}
