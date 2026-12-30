import {
  AmbientLight,
  DirectionalLight,
  PerspectiveCamera,
  Raycaster,
  Scene,
  Vector2,
  WebGLRenderer,
} from 'three'
import { OrbitControls } from 'three/addons/controls/OrbitControls.js'
import type { ComponentKind } from '@/features/hardware/twinState.schema'
import { PcModel } from './pcModel'

const EXPLOSION_SPEED = 0.12
const CLICK_TOLERANCE_PX = 5

export interface TwinSceneOptions {
  reducedMotion: boolean
  onPick: (kind: ComponentKind | null) => void
}

/**
 * Draws only when something changes: a monitoring tool must not load the GPU it measures.
 * Throws when WebGL is not available.
 */
export class TwinScene {
  private readonly renderer: WebGLRenderer
  private readonly scene = new Scene()
  private readonly camera = new PerspectiveCamera(40, 1, 0.1, 100)
  private readonly controls: OrbitControls
  private readonly model = new PcModel()
  private readonly listeners = new AbortController()
  private readonly resizeObserver: ResizeObserver
  private explosion = 0
  private explosionTarget = 0
  private frame: number | null = null
  private pressedAt = new Vector2()

  constructor(
    private readonly canvas: HTMLCanvasElement,
    private readonly options: TwinSceneOptions,
  ) {
    this.renderer = new WebGLRenderer({ canvas, antialias: true, alpha: true })
    this.renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2))

    const key = new DirectionalLight('#ffffff', 2.6)
    key.position.set(3, 5, 6)
    this.scene.add(new AmbientLight('#ffffff', 1.4), key, this.model.root)
    this.camera.position.set(4.2, 2.6, 8.2)

    this.controls = new OrbitControls(this.camera, canvas)
    this.controls.enableDamping = !options.reducedMotion
    this.controls.enablePan = false
    this.controls.minDistance = 5
    this.controls.maxDistance = 16
    this.controls.addEventListener('change', this.requestRender)

    const { signal } = this.listeners
    canvas.addEventListener('pointerdown', this.onPointerDown, { signal })
    canvas.addEventListener('pointerup', this.onPointerUp, { signal })

    this.resizeObserver = new ResizeObserver(this.resize)
    this.resizeObserver.observe(canvas)
  }

  setTemperatures(temperatures: ReadonlyMap<ComponentKind, number | null>): void {
    this.model.setTemperatures(temperatures)
    this.requestRender()
  }

  setSelected(kind: ComponentKind | null): void {
    this.model.setSelected(kind)
    this.requestRender()
  }

  setExploded(isExploded: boolean): void {
    this.explosionTarget = isExploded ? 1 : 0
    if (this.options.reducedMotion) this.explosion = this.explosionTarget
    this.model.setExplosion(this.explosion)
    this.requestRender()
  }

  dispose(): void {
    if (this.frame !== null) cancelAnimationFrame(this.frame)
    this.listeners.abort()
    this.resizeObserver.disconnect()
    this.controls.dispose()
    this.model.dispose()
    this.renderer.dispose()
  }

  private readonly requestRender = (): void => {
    this.frame ??= requestAnimationFrame(this.render)
  }

  private readonly render = (): void => {
    this.frame = null
    this.stepExplosion()
    // With damping, update() fires 'change' until the camera stops, which asks for the next frame.
    this.controls.update()
    this.renderer.render(this.scene, this.camera)
  }

  private stepExplosion(): void {
    const remaining = this.explosionTarget - this.explosion
    if (remaining === 0) return
    this.explosion =
      Math.abs(remaining) < 0.005
        ? this.explosionTarget
        : this.explosion + remaining * EXPLOSION_SPEED
    this.model.setExplosion(this.explosion)
    this.requestRender()
  }

  private readonly resize = (): void => {
    const { clientWidth, clientHeight } = this.canvas
    if (clientWidth === 0 || clientHeight === 0) return
    this.renderer.setSize(clientWidth, clientHeight, false)
    this.camera.aspect = clientWidth / clientHeight
    this.camera.updateProjectionMatrix()
    this.requestRender()
  }

  private readonly onPointerDown = (event: PointerEvent): void => {
    this.pressedAt.set(event.clientX, event.clientY)
  }

  private readonly onPointerUp = (event: PointerEvent): void => {
    // Turning the camera is not a click.
    const moved = this.pressedAt.distanceTo(new Vector2(event.clientX, event.clientY))
    if (moved <= CLICK_TOLERANCE_PX) this.options.onPick(this.pick(event))
  }

  private pick(event: PointerEvent): ComponentKind | null {
    const bounds = this.canvas.getBoundingClientRect()
    const pointer = new Vector2(
      ((event.clientX - bounds.left) / bounds.width) * 2 - 1,
      -((event.clientY - bounds.top) / bounds.height) * 2 + 1,
    )
    const raycaster = new Raycaster()
    raycaster.setFromCamera(pointer, this.camera)
    const [hit] = raycaster.intersectObjects(this.model.clickableMeshes, false)
    return this.model.kindOf(hit?.object)
  }
}
