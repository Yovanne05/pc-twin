import { Color } from 'three'
import { describe, expect, it } from 'vitest'
import { HEAT_STOPS, heatColor } from './heatColor'
import { CASE_SIZE, PC_PARTS } from './pcLayout'
import { PcModel } from './pcModel'

describe('heatColor', () => {
  it('goes from blue to red and stays there beyond the scale', () => {
    expect(heatColor(10).equals(heatColor(30))).toBe(true)
    expect(heatColor(120).equals(heatColor(95))).toBe(true)
    expect(heatColor(20).b).toBeGreaterThan(heatColor(20).r)
    expect(heatColor(95).r).toBeGreaterThan(heatColor(95).b)
  })

  it.each(HEAT_STOPS)('gives the exact color of the legend at $celsius °C', ({ celsius, hex }) => {
    expect(heatColor(celsius).equals(new Color(hex))).toBe(true)
  })

  it('is neutral without a temperature', () => {
    expect(heatColor(null).equals(heatColor(30))).toBe(false)
  })
})

describe('PC layout', () => {
  it.each(PC_PARTS)('keeps $id inside the case', ({ position, size }) => {
    for (const axis of [0, 1, 2] as const) {
      expect(Math.abs(position[axis]) + size[axis] / 2).toBeLessThanOrEqual(CASE_SIZE[axis] / 2)
    }
  })

  it('has at least one part for each kind of component', () => {
    expect(new Set(PC_PARTS.flatMap(({ kind }) => kind ?? []))).toEqual(
      new Set(['CPU', 'GPU', 'MEMORY', 'MOTHERBOARD', 'STORAGE']),
    )
  })
})

describe('PcModel', () => {
  it('comes back to its place after the exploded view', () => {
    const model = new PcModel()
    const positions = () => model.root.children.map((part) => part.position.toArray())
    const assembled = positions()

    model.setExplosion(1)
    expect(positions()).not.toEqual(assembled)

    model.setExplosion(0)
    expect(positions()).toEqual(assembled)
  })

  it('finds the component behind each mesh that can be clicked', () => {
    const model = new PcModel()

    const kinds = new Set(model.clickableMeshes.map((mesh) => model.kindOf(mesh)))

    expect(kinds).toEqual(new Set(['CPU', 'GPU', 'MEMORY', 'MOTHERBOARD', 'STORAGE']))
    expect(model.kindOf(model.root)).toBeNull()
  })
})
