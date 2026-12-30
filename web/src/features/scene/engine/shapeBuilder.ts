import { BoxGeometry, Mesh, type BufferGeometry, type Material } from 'three'
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js'
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js'
import type { Vector } from './pcLayout'

/** What a surface is made of. `heat` and `heatTint` take the color of the temperature. */
export type Surface =
  'shell' | 'plastic' | 'metal' | 'board' | 'panel' | 'glass' | 'light' | 'heat' | 'heatTint'

/** Collects small shapes and merges them by surface, so that a part costs a few draw calls. */
export class ShapeBuilder {
  private readonly geometries = new Map<Surface, BufferGeometry[]>()

  add(surface: Surface, geometry: BufferGeometry, position: Vector = [0, 0, 0]): this {
    geometry.translate(...position)
    const flat = geometry.index ? geometry.toNonIndexed() : geometry
    if (flat !== geometry) geometry.dispose()
    this.geometries.set(surface, [...(this.geometries.get(surface) ?? []), flat])
    return this
  }

  box(surface: Surface, size: Vector, position?: Vector): this {
    return this.add(surface, new BoxGeometry(...size), position)
  }

  roundedBox(surface: Surface, size: Vector, radius: number, position?: Vector): this {
    return this.add(surface, new RoundedBoxGeometry(...size, 3, radius), position)
  }

  build(materials: Record<Surface, Material>): Mesh[] {
    return [...this.geometries].map(([surface, geometries]) => {
      const mesh = new Mesh(mergeGeometries(geometries), materials[surface])
      for (const geometry of geometries) geometry.dispose()
      mesh.castShadow = surface !== 'glass'
      mesh.receiveShadow = surface !== 'glass'
      return mesh
    })
  }
}
