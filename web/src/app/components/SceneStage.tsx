import { useMemo, useRef, useState } from 'react'
import type { ComponentView } from '@/features/hardware/models/hardware.model'
import { HeatLegend } from '@/features/scene/components/HeatLegend'
import { TwinSceneView, type TwinSceneHandle } from '@/features/scene/components/TwinSceneView'
import { Button } from '@/shared/ui/Button'
import { ErrorBoundary } from '@/shared/ui/ErrorBoundary'
import { toPartViews } from '../mappers/part.mapper'
import styles from './SceneStage.module.css'

interface SceneStageProps {
  components: ComponentView[]
  selected: ComponentView | null
  onSelect: (id: string | null) => void
}

/** The PC in 3D and its controls. */
export function SceneStage({ components, selected, onSelect }: SceneStageProps) {
  const [isExploded, setIsExploded] = useState(false)
  const sceneRef = useRef<TwinSceneHandle>(null)
  const parts = useMemo(() => toPartViews(components), [components])
  return (
    <>
      <ErrorBoundary fallback={<SceneFallback />}>
        <TwinSceneView
          ref={sceneRef}
          parts={parts}
          selectedKind={selected?.kind ?? null}
          isExploded={isExploded}
          onPick={(kind) => onSelect(components.find((item) => item.kind === kind)?.id ?? null)}
        />
      </ErrorBoundary>
      <footer className={styles.controls}>
        <HeatLegend />
        <div className={styles.actions}>
          <Button icon="center" onClick={() => sceneRef.current?.resetView()}>
            Recentrer
          </Button>
          <Button
            icon={isExploded ? 'assemble' : 'explode'}
            onClick={() => setIsExploded(!isExploded)}
          >
            {isExploded ? 'Remonter le PC' : 'Éclater la vue'}
          </Button>
        </div>
      </footer>
    </>
  )
}

function SceneFallback() {
  return (
    <p className={styles.fallback} role="status">
      La vue 3D n’est pas disponible sur ce PC. Les mesures restent visibles dans la liste.
    </p>
  )
}
