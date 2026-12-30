import {
  useEffect,
  useEffectEvent,
  useImperativeHandle,
  useMemo,
  useRef,
  useState,
  type Ref,
} from 'react'
import type { ComponentKind, Severity } from '@/features/hardware/twinState.schema'
import { cx } from '@/shared/ui/cx'
import { TwinScene, type LabelPosition } from './twinScene'
import styles from './TwinSceneView.module.css'

export interface PartView {
  label: string
  temperature: number | null
  temperatureLabel: string
  severity: Severity | null
}

export interface TwinSceneHandle {
  resetView: () => void
}

interface TwinSceneViewProps {
  ref?: Ref<TwinSceneHandle>
  parts: ReadonlyMap<ComponentKind, PartView>
  selectedKind: ComponentKind | null
  isExploded: boolean
  onPick: (kind: ComponentKind | null) => void
}

const SEVERITY_CLASSES: Record<Severity, string | undefined> = {
  WARNING: styles.warning,
  CRITICAL: styles.critical,
}

/** Throws when WebGL is not available: wrap it in an error boundary. */
export function TwinSceneView({
  ref,
  parts,
  selectedKind,
  isExploded,
  onPick,
}: TwinSceneViewProps) {
  const canvasRef = useRef<HTMLCanvasElement>(null)
  const labelsRef = useRef<HTMLDivElement>(null)
  const sceneRef = useRef<TwinScene | null>(null)
  const [hoveredKind, setHoveredKind] = useState<ComponentKind | null>(null)
  const handlePick = useEffectEvent(onPick)

  // Only the parts that matter right now, so that labels do not hide the PC.
  const shownParts = [...parts].filter(
    ([kind, { severity }]) => severity !== null || kind === selectedKind || kind === hoveredKind,
  )
  const shownKinds = shownParts.map(([kind]) => kind).join()
  const temperatures = useMemo(
    () => new Map([...parts].map(([kind, { temperature }]) => [kind, temperature])),
    [parts],
  )

  useEffect(() => {
    if (!canvasRef.current) return
    const scene = new TwinScene(canvasRef.current, {
      reducedMotion: window.matchMedia('(prefers-reduced-motion: reduce)').matches,
      onPick: (kind) => handlePick(kind),
      onHover: setHoveredKind,
      onRender: (positionOf) => placeLabels(labelsRef.current, positionOf),
    })
    sceneRef.current = scene
    return () => {
      sceneRef.current = null
      scene.dispose()
    }
  }, [])

  useEffect(() => sceneRef.current?.setTemperatures(temperatures), [temperatures])
  useEffect(() => sceneRef.current?.setSelected(selectedKind), [selectedKind])
  useEffect(() => sceneRef.current?.setExploded(isExploded), [isExploded])
  // A label that just appeared has no position until the next drawing.
  useEffect(() => sceneRef.current?.refresh(), [shownKinds])
  useImperativeHandle(ref, () => ({ resetView: () => sceneRef.current?.resetView() }), [])

  return (
    <div className={styles.view}>
      <canvas
        ref={canvasRef}
        role="img"
        aria-label="PC en 3D. Chaque pièce est aussi accessible dans la liste des composants."
      />
      {/* Same information as the list, so hidden from screen readers. */}
      <div ref={labelsRef} aria-hidden="true">
        {shownParts.map(([kind, { label, temperature, temperatureLabel, severity }]) => (
          <div key={kind} className={styles.anchor} data-kind={kind}>
            <span className={cx(styles.label, severity && SEVERITY_CLASSES[severity])}>
              {label}
              {temperature !== null && <strong>{temperatureLabel}</strong>}
            </span>
          </div>
        ))}
      </div>
    </div>
  )
}

/** Moves the labels without going through React: this runs on each drawing. */
function placeLabels(container: HTMLElement | null, positionOf: LabelPosition) {
  for (const label of container?.querySelectorAll<HTMLElement>('[data-kind]') ?? []) {
    const position = positionOf(label.dataset.kind as ComponentKind)
    if (position) label.style.transform = `translate(${position.x}px, ${position.y}px)`
  }
}
