import { Color, MeshStandardMaterial } from 'three'
import type { Surface } from './shapeBuilder'

const BARE_METAL = new Color('#aeb6c2')
const FIN_TINT = 0.95
/** Painted surfaces also get the lamp: darker paint keeps the color readable. */
const FIN_SHADE = 0.5

export type PartMaterials = Record<Surface, MeshStandardMaterial>
type SharedSurface = Exclude<Surface, 'heat' | 'heatTint'>

/** Surfaces whose color never changes: one instance for the whole PC. */
export function createSharedMaterials(): Record<SharedSurface, MeshStandardMaterial> {
  return {
    shell: new MeshStandardMaterial({ color: '#343a46', roughness: 0.42, metalness: 0.55 }),
    plastic: new MeshStandardMaterial({ color: '#171a20', roughness: 0.7, metalness: 0.1 }),
    metal: new MeshStandardMaterial({ color: BARE_METAL, roughness: 0.32, metalness: 0.9 }),
    board: new MeshStandardMaterial({ color: '#16302f', roughness: 0.65, metalness: 0.15 }),
    panel: new MeshStandardMaterial({ color: '#1b1f27', roughness: 0.7, metalness: 0.3 }),
    light: new MeshStandardMaterial({
      color: '#8b95a7',
      emissive: '#8b95a7',
      emissiveIntensity: 0.35,
    }),
    glass: new MeshStandardMaterial({
      color: '#a9bdd6',
      roughness: 0.08,
      transparent: true,
      opacity: 0.03,
      depthWrite: false,
    }),
  }
}

/** Surfaces that show the temperature of one part. */
export function createHeatMaterials() {
  return {
    // Light only, without tone mapping: exactly the color of the legend.
    heat: new MeshStandardMaterial({ color: '#000000', envMapIntensity: 0, toneMapped: false }),
    heatTint: new MeshStandardMaterial({ roughness: 0.6, metalness: 0.1 }),
  }
}

export function applyHeat(
  { heat, heatTint }: ReturnType<typeof createHeatMaterials>,
  color: Color,
): void {
  heat.emissive.copy(color)
  heatTint.color.copy(BARE_METAL).lerp(color, FIN_TINT).multiplyScalar(FIN_SHADE)
}
