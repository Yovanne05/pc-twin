import {
  BoxGeometry,
  EdgesGeometry,
  Group,
  LineBasicMaterial,
  LineSegments,
  Mesh,
  Vector3,
  type Material,
} from 'three'
import type { ComponentKind } from '@/features/hardware/models/hardware.model'
import { heatColor } from './heatColor'
import { applyHeat, createHeatMaterials, createSharedMaterials } from './materials'
import { createCaseShape, PART_SHAPES } from './partShapes'
import { PC_PARTS, type PartLayout, type Vector } from './pcLayout'

const OUTLINE_COLOR = '#8db8e8'
const OUTLINE_MARGIN = 0.05

interface Part {
  layout: PartLayout
  group: Group
  meshes: Mesh[]
  outline: LineSegments
  heat: ReturnType<typeof createHeatMaterials>
}

/** The 3D PC, drawn from simple shapes. */
export class PcModel {
  readonly root = new Group()
  private readonly shared = createSharedMaterials()
  private readonly outlineMaterial = new LineBasicMaterial({ color: OUTLINE_COLOR })
  private readonly parts: Part[] = PC_PARTS.map((layout) => this.createPart(layout))

  constructor() {
    const shell = createCaseShape().build({ ...this.shared, ...createHeatMaterials() })
    this.root.add(...shell, ...this.parts.map((part) => part.group))
  }

  get clickableMeshes(): Mesh[] {
    return this.parts.filter(({ layout }) => layout.kind !== null).flatMap(({ meshes }) => meshes)
  }

  kindOf(object: unknown): ComponentKind | null {
    const owner = this.parts.find(({ meshes }) => meshes.some((mesh) => mesh === object))
    return owner?.layout.kind ?? null
  }

  /** Middle of the top edge of the part, on the glass side: where its label points. */
  anchorOf(kind: ComponentKind): Vector3 | null {
    const part = this.parts.find(({ layout }) => layout.kind === kind)
    if (!part) return null
    const [, height, depth] = part.layout.size
    return part.group.position.clone().add(new Vector3(0, height / 2, depth / 2))
  }

  setTemperatures(temperatures: ReadonlyMap<ComponentKind, number | null>): void {
    for (const { layout, heat } of this.parts) {
      if (layout.kind) applyHeat(heat, heatColor(temperatures.get(layout.kind) ?? null))
    }
  }

  setSelected(kind: ComponentKind | null): void {
    for (const { layout, outline } of this.parts) {
      outline.visible = kind !== null && layout.kind === kind
    }
  }

  /** 0: assembled, 1: fully exploded. */
  setExplosion(ratio: number): void {
    for (const { layout, group } of this.parts) {
      group.position.set(...layout.position).addScaledVector(new Vector3(...layout.explode), ratio)
    }
  }

  dispose(): void {
    const materials = new Set<Material>()
    this.root.traverse((object) => {
      if (object instanceof Mesh || object instanceof LineSegments) {
        const { geometry, material } = object as Mesh<BoxGeometry, Material>
        geometry.dispose()
        materials.add(material)
      }
    })
    for (const material of materials) material.dispose()
  }

  private createPart(layout: PartLayout): Part {
    const heat = createHeatMaterials()
    applyHeat(heat, heatColor(null))
    const meshes = PART_SHAPES[layout.shape](layout.size).build({ ...this.shared, ...heat })
    const outline = new LineSegments(createOutline(layout.size), this.outlineMaterial)
    outline.visible = false
    const group = new Group()
    group.position.set(...layout.position)
    group.add(...meshes, outline)
    return { layout, group, meshes, outline, heat }
  }
}

function createOutline([width, height, depth]: Vector): EdgesGeometry {
  const box = new BoxGeometry(
    width + OUTLINE_MARGIN,
    height + OUTLINE_MARGIN,
    depth + OUTLINE_MARGIN,
  )
  const edges = new EdgesGeometry(box)
  box.dispose()
  return edges
}
