import type { ComponentView } from '@/features/hardware/hardware.mapper'
import type { ComponentKind } from '@/features/hardware/twinState.schema'
import type { PartView } from '@/features/scene/TwinSceneView'

/** The scene has one part per kind: the hottest component speaks for the others. */
export function toPartViews(components: ComponentView[]): ReadonlyMap<ComponentKind, PartView> {
  const byKind = new Map<ComponentKind, PartView>()
  for (const { kind, kindLabel, temperature, temperatureLabel, severity } of components) {
    const known = byKind.get(kind)
    if (known && (known.temperature ?? 0) >= (temperature ?? 0)) continue
    byKind.set(kind, { label: kindLabel, temperature, temperatureLabel, severity })
  }
  return byKind
}
