import { BoxGeometry, CylinderGeometry, ExtrudeGeometry, Path, Shape, TorusGeometry } from 'three'
import { CASE_SIZE, type PartShape, type Vector } from './pcLayout'
import { ShapeBuilder, type Surface } from './shapeBuilder'

const BLADES = 9

/** Draws a part around the origin, within the given size. Axes: see pcLayout. */
export const PART_SHAPES: Record<PartShape, (size: Vector) => ShapeBuilder> = {
  motherboard,
  cooler,
  'graphics-card': graphicsCard,
  ssd,
  memory,
  'power-supply': powerSupply,
  fan: ([thickness, diameter]) => {
    const builder = new ShapeBuilder()
    addFanFrame(builder, thickness, diameter, 'light', [0, 0, 0])
    return builder
  },
}

function motherboard([width, height, depth]: Vector): ShapeBuilder {
  const front = depth / 2
  const builder = new ShapeBuilder()
    .box('board', [width, height, depth * 0.5], [0, 0, -depth * 0.25])
    // Rear connectors, then the two heatsinks around the processor.
    .roundedBox('shell', [0.34, 1.25, 0.36], 0.03, [-width / 2 + 0.18, 0.75, 0.18])
    .roundedBox('heatTint', [0.9, 0.24, 0.2], 0.03, [-0.15, height / 2 - 0.16, 0.1])
    .roundedBox('heatTint', [0.62, 0.62, 0.08], 0.03, [0.72, -0.95, 0.04])
    .box('heat', [0.03, 1.0, 0.02], [-width / 2 + 0.37, 0.75, 0.33])
    .box('plastic', [0.14, 0.62, 0.1], [width / 2 - 0.1, 0.45, 0.03])
  for (const y of [-0.75, -1.05, -1.35]) {
    builder.box('plastic', [1.35, 0.08, 0.08], [-0.42, y, front - 0.02])
    builder.box('metal', [1.3, 0.015, 0.085], [-0.42, y, front - 0.02])
  }
  return builder
}

/** Tower cooler: a stack of fins on heat pipes, with a fan on the front side. */
function cooler([width, height, depth]: Vector): ShapeBuilder {
  const builder = new ShapeBuilder()
  const fanThickness = 0.22
  const finWidth = width - fanThickness - 0.02
  const finX = -width / 2 + finWidth / 2
  const finDepth = depth - 0.35
  const fins = 24
  for (let index = 0; index < fins; index++) {
    const z = depth / 2 - 0.05 - (index * finDepth) / fins
    builder.box('heatTint', [finWidth, height, 0.018], [finX, 0, z])
  }
  for (const y of [-0.42, -0.2, 0.2, 0.42]) {
    const pipe = new CylinderGeometry(0.035, 0.035, depth - 0.05, 12).rotateX(Math.PI / 2)
    builder.add('metal', pipe, [finX, y, -0.02])
  }
  builder
    .box('metal', [0.45, 0.45, 0.14], [finX, 0, -depth / 2 + 0.07])
    .roundedBox('heatTint', [finWidth, height, 0.04], 0.015, [finX, 0, depth / 2 - 0.02])
  addFanFrame(builder, fanThickness, height, 'heat', [width / 2 - fanThickness / 2, 0, 0.12])
  return builder
}

function graphicsCard([width, height, depth]: Vector): ShapeBuilder {
  const builder = new ShapeBuilder()
    .roundedBox('shell', [width, height * 0.72, depth], 0.06, [0, -0.02, 0])
    .box('heatTint', [width - 0.1, 0.025, depth - 0.08], [0, height * 0.37, 0])
    .box('metal', [0.03, height, depth * 0.95], [-width / 2 + 0.015, 0, 0])
    // Light bar on the edge that faces the glass.
    .box('heat', [width * 0.72, 0.07, 0.015], [0.1, 0.02, depth / 2 - 0.002])
    .box('plastic', [0.32, 0.1, 0.12], [0.35, height * 0.42, depth / 2 - 0.1])
  for (let index = 0; index < 9; index++) {
    builder.box('plastic', [0.035, 0.012, 0.62], [0.55 + index * 0.075, height * 0.4, -0.05])
  }
  for (const x of [-0.82, 0, 0.82]) {
    const ring = new TorusGeometry(0.36, 0.02, 8, 40).rotateX(Math.PI / 2)
    builder.add('heat', ring, [x, -height * 0.4, 0])
    addBlades(builder, 0.34, 0.08, 'y', [x, -height * 0.38, 0])
  }
  return builder
}

function ssd([width, height, depth]: Vector): ShapeBuilder {
  const builder = new ShapeBuilder()
    .box('heatTint', [width, height, depth * 0.6], [0, 0, -depth * 0.2])
    .box('heat', [0.03, height * 0.7, 0.01], [width / 2 - 0.08, 0, depth * 0.3])
  for (const y of [-0.075, -0.025, 0.025, 0.075]) {
    builder.box('shell', [width * 0.78, 0.028, depth * 0.4], [-0.05, y, depth * 0.3])
  }
  return builder
}

function memory([width, height, depth]: Vector): ShapeBuilder {
  return new ShapeBuilder()
    .box('board', [width * 0.3, height, depth * 0.3], [0, 0, -depth * 0.35])
    .roundedBox('shell', [width, height, depth * 0.7], 0.012, [0, 0, 0])
    .roundedBox('heat', [width * 0.7, height * 0.94, depth * 0.14], 0.012, [0, 0, depth * 0.42])
}

function powerSupply([width, height, depth]: Vector): ShapeBuilder {
  const side = depth / 2
  const builder = new ShapeBuilder()
    .roundedBox('shell', [width, height, depth - 0.02], 0.04)
    .box('plastic', [width * 0.7, height * 0.5, 0.01], [0, 0, side - 0.006])
    .box('metal', [width * 0.7, 0.02, 0.012], [0, height * 0.26, side - 0.006])
  for (const z of [-0.45, -0.2, 0.05, 0.3]) {
    builder.box('plastic', [0.03, 0.14, 0.18], [width / 2 - 0.012, 0.12, z])
  }
  return builder
}

/** Panels, feet and glass. The front stays see-through, to show the fans behind it. */
export function createCaseShape(): ShapeBuilder {
  const [width, height, depth] = CASE_SIZE
  const [x, y, z] = [width / 2, height / 2, depth / 2]
  const wall = 0.05
  const builder = new ShapeBuilder()
    .box('panel', [width, height, wall], [0, 0, -z - wall / 2])
    .box('panel', [width, wall, depth], [0, -y - wall / 2, 0])
    .box('panel', [width, wall, depth], [0, y + wall / 2, 0])
    .box('panel', [wall, height, depth], [-x - wall / 2, 0, 0])
    .box('glass', [width, height, 0.02], [0, 0, z + 0.02])
    .box('glass', [0.02, height, depth], [x + 0.02, 0, 0])
  for (const [postX, postZ] of [
    [-x, z],
    [x, z],
    [x, -z],
  ] as const) {
    builder.box('panel', [0.08, height + wall * 2, 0.08], [postX, 0, postZ])
  }
  for (const footX of [-x + 0.4, x - 0.4]) {
    for (const footZ of [-z + 0.25, z - 0.25]) {
      builder.box('plastic', [0.45, 0.14, 0.25], [footX, -y - wall - 0.07, footZ])
    }
  }
  return builder
}

/** A fan that blows along x. */
function addFanFrame(
  builder: ShapeBuilder,
  thickness: number,
  diameter: number,
  ring: Surface,
  position: Vector,
): void {
  const half = diameter / 2
  const radius = half * 0.92
  const outline = new Shape()
    .moveTo(-half, -half)
    .lineTo(half, -half)
    .lineTo(half, half)
    .lineTo(-half, half)
    .closePath()
  outline.holes.push(new Path().absarc(0, 0, radius, 0, Math.PI * 2, true))
  const frame = new ExtrudeGeometry(outline, {
    depth: thickness * 0.9,
    bevelEnabled: false,
    curveSegments: 40,
  })
  frame.translate(0, 0, -thickness * 0.45).rotateY(Math.PI / 2)
  builder.add('shell', frame, position)

  const [x, y, z] = position
  for (const side of [-1, 1]) {
    const light = new TorusGeometry(radius * 0.97, 0.018, 8, 48).rotateY(Math.PI / 2)
    builder.add(ring, light, [x + side * thickness * 0.38, y, z])
  }
  addBlades(builder, radius * 0.92, thickness * 0.5, 'x', position)
}

function addBlades(
  builder: ShapeBuilder,
  radius: number,
  thickness: number,
  axis: 'x' | 'y',
  position: Vector,
): void {
  const parts: [Surface, BoxGeometry | CylinderGeometry][] = [
    ['shell', new CylinderGeometry(radius * 0.28, radius * 0.28, thickness, 24)],
  ]
  for (let index = 0; index < BLADES; index++) {
    const blade = new BoxGeometry(radius * 0.74, 0.012, radius * 0.42)
      .rotateX(0.5)
      .translate(radius * 0.6, 0, 0)
      .rotateY((index * Math.PI * 2) / BLADES)
    parts.push(['plastic', blade])
  }
  for (const [surface, geometry] of parts) {
    if (axis === 'x') geometry.rotateZ(Math.PI / 2)
    builder.add(surface, geometry, position)
  }
}
