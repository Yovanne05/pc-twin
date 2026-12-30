import { Color } from 'three'

const NEUTRAL = new Color('#7d8695')

/** Cold to hot. Values in between are blended. */
const STOPS = [
  { celsius: 30, color: new Color('#3b82c4') },
  { celsius: 55, color: new Color('#4fae7b') },
  { celsius: 75, color: new Color('#e2a63b') },
  { celsius: 95, color: new Color('#d9412f') },
] as const

export function heatColor(celsius: number | null): Color {
  if (celsius === null) return NEUTRAL.clone()

  const upper = STOPS.findIndex((stop) => celsius <= stop.celsius)
  if (upper === 0) return STOPS[0].color.clone()
  const to = STOPS[upper]
  const from = STOPS[upper - 1]
  if (!to || !from) return STOPS[3].color.clone()

  const ratio = (celsius - from.celsius) / (to.celsius - from.celsius)
  return from.color.clone().lerp(to.color, ratio)
}
