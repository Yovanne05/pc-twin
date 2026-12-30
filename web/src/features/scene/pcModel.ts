import {
  BoxGeometry,
  Color,
  CylinderGeometry,
  EdgesGeometry,
  Group,
  LineBasicMaterial,
  LineSegments,
  Mesh,
  MeshStandardMaterial,
  Vector3,
  type BufferGeometry,
} from 'three'
import type { ComponentKind } from '@/features/hardware/twinState.schema'
import { heatColor } from './heatColor'
import { CASE_SIZE, PC_PARTS, type PartLayout } from './pcLayout'

const PASSIVE_COLOR = '#4a5160'
const SELECTED_GLOW = new Color('#ffffff')
const NO_GLOW = new Color('#000000')

export type PartMesh = Mesh<BufferGeometry, MeshStandardMaterial>

interface Part {
  layout: PartLayout
  mesh: PartMesh
}

/** The 3D PC. Boxes for now; real .glb models will replace them here without touching the scene. */
export class PcModel {
  readonly root = new Group()
  private readonly parts: Part[] = PC_PARTS.map((layout) => ({ layout, mesh: createMesh(layout) }))

  constructor() {
    this.root.add(createCase(), ...this.parts.map((part) => part.mesh))
  }

  get clickableMeshes(): PartMesh[] {
    return this.parts.filter((part) => part.layout.kind !== null).map((part) => part.mesh)
  }

  kindOf(mesh: unknown): ComponentKind | null {
    return this.parts.find((part) => part.mesh === mesh)?.layout.kind ?? null
  }

  setTemperatures(temperatures: ReadonlyMap<ComponentKind, number | null>): void {
    for (const { layout, mesh } of this.parts) {
      if (layout.kind) mesh.material.color.copy(heatColor(temperatures.get(layout.kind) ?? null))
    }
  }

  setSelected(kind: ComponentKind | null): void {
    for (const { layout, mesh } of this.parts) {
      const isSelected = kind !== null && layout.kind === kind
      mesh.material.emissive.copy(isSelected ? SELECTED_GLOW : NO_GLOW)
    }
  }

  /** 0: assembled, 1: fully exploded. */
  setExplosion(ratio: number): void {
    for (const { layout, mesh } of this.parts) {
      mesh.position.set(...layout.position).addScaledVector(new Vector3(...layout.explode), ratio)
    }
  }

  dispose(): void {
    this.root.traverse((object) => {
      if (object instanceof Mesh || object instanceof LineSegments) {
        ;(object.geometry as BufferGeometry).dispose()
        ;(object.material as MeshStandardMaterial | LineBasicMaterial).dispose()
      }
    })
  }
}

function createMesh(layout: PartLayout): PartMesh {
  const material = new MeshStandardMaterial({
    color: layout.kind ? heatColor(null) : PASSIVE_COLOR,
    roughness: 0.55,
    metalness: 0.2,
    emissiveIntensity: 0.22,
  })
  const mesh = new Mesh<BufferGeometry, MeshStandardMaterial>(createGeometry(layout), material)
  mesh.position.set(...layout.position)
  mesh.add(createEdges(mesh.geometry, 0.35))
  return mesh
}

function createGeometry({ shape, size }: PartLayout): BufferGeometry {
  if (shape === 'box') return new BoxGeometry(...size)
  const [thickness, diameter] = size
  return new CylinderGeometry(diameter / 2, diameter / 2, thickness, 32).rotateZ(Math.PI / 2)
}

function createCase(): LineSegments {
  const box = new BoxGeometry(...CASE_SIZE)
  const edges = createEdges(box, 0.8)
  box.dispose()
  return edges
}

function createEdges(geometry: BufferGeometry, opacity: number): LineSegments {
  const material = new LineBasicMaterial({ color: '#8b95a7', transparent: true, opacity })
  return new LineSegments(new EdgesGeometry(geometry, 30), material)
}
