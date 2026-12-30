import type { ComponentKind } from '@/features/hardware/models/hardware.model'

export type Vector = readonly [x: number, y: number, z: number]
export type PartShape =
  'motherboard' | 'cooler' | 'graphics-card' | 'ssd' | 'memory' | 'power-supply' | 'fan'

export interface PartLayout {
  id: string
  /** Null for a part without sensors: drawn, but not clickable. */
  kind: ComponentKind | null
  shape: PartShape
  position: Vector
  size: Vector
  /** Where the part moves in the exploded view. */
  explode: Vector
}

/**
 * Generic ATX tower, seen from the glass side. 1 unit = 10 cm.
 * x: back to front, y: bottom to top, z: motherboard tray to glass.
 */
export const CASE_SIZE: Vector = [4.6, 4.6, 2.2]

const MEMORY_STICKS = [0, 1, 2, 3].map((index): PartLayout => ({
  id: `memory-${index}`,
  kind: 'MEMORY',
  shape: 'memory',
  position: [-0.05 + index * 0.12, 1.25, -0.58],
  size: [0.06, 1.33, 0.4],
  explode: [0.3 + index * 0.15, 0.3, 1.4],
}))

const FRONT_FANS = [1.35, 0, -1.35].map((y, index): PartLayout => ({
  id: `front-fan-${index}`,
  kind: null,
  shape: 'fan',
  position: [2.1, y, 0],
  size: [0.25, 1.2, 1.2],
  explode: [1, 0, 0],
}))

export const PC_PARTS: readonly PartLayout[] = [
  {
    id: 'motherboard',
    kind: 'MOTHERBOARD',
    shape: 'motherboard',
    position: [-0.8, 0.65, -0.85],
    size: [2.44, 3.05, 0.08],
    explode: [0, 0, 0.3],
  },
  {
    id: 'cpu-cooler',
    kind: 'CPU',
    shape: 'cooler',
    position: [-0.95, 1.3, -0.05],
    size: [0.7, 1.2, 1.45],
    explode: [-0.4, 0.3, 1.9],
  },
  {
    id: 'gpu',
    kind: 'GPU',
    shape: 'graphics-card',
    position: [-0.6, -0.15, -0.15],
    size: [2.6, 0.45, 1.2],
    explode: [0, -0.5, 2],
  },
  {
    id: 'ssd',
    kind: 'STORAGE',
    shape: 'ssd',
    position: [-0.8, 0.32, -0.76],
    size: [0.8, 0.22, 0.06],
    explode: [1.6, 0, 1],
  },
  {
    id: 'power-supply',
    kind: null,
    shape: 'power-supply',
    position: [-1.4, -1.75, -0.1],
    size: [1.4, 0.86, 1.5],
    explode: [0, 0, 1.9],
  },
  {
    id: 'rear-fan',
    kind: null,
    shape: 'fan',
    position: [-2.12, 1.4, 0],
    size: [0.25, 1.2, 1.2],
    explode: [-1, 0, 0],
  },
  ...MEMORY_STICKS,
  ...FRONT_FANS,
]
