import {
  ACESFilmicToneMapping,
  CircleGeometry,
  DirectionalLight,
  Mesh,
  MeshStandardMaterial,
  PCFShadowMap,
  PerspectiveCamera,
  PMREMGenerator,
  Raycaster,
  Scene,
  Vector2,
  WebGLRenderer,
  type Texture,
} from 'three'
import { OrbitControls } from 'three/addons/controls/OrbitControls.js'
import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js'
import type { ComponentKind } from '@/features/hardware/models/hardware.model'
import { CASE_SIZE } from './pcLayout'
import { PcModel } from './pcModel'

const EXPLOSION_SPEED = 0.12
const CLICK_TOLERANCE_PX = 5
const HOME_VIEW = [3.7, 2, 8.6] as const

/** Where to write the label of a part, in pixels from the top left of the canvas. */
export type LabelPosition = (kind: ComponentKind) => { x: number; y: number } | null

export interface TwinSceneOptions {
  reducedMotion: boolean
  onPick: (kind: ComponentKind | null) => void
  onHover: (kind: ComponentKind | null) => void
  /** Called after each drawing, to move the labels with the parts. */
  onRender: (positionOf: LabelPosition) => void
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
  private readonly floor = createFloor()
  private readonly environment: Texture
  private readonly listeners = new AbortController()
  private readonly resizeObserver: ResizeObserver
  private explosion = 0
  private explosionTarget = 0
  private frame: number | null = null
  private pressedAt = new Vector2()
  private hovered: ComponentKind | null = null
  private shownTemperatures = ''

  constructor(
    private readonly canvas: HTMLCanvasElement,
    private readonly options: TwinSceneOptions,
  ) {
    this.renderer = new WebGLRenderer({ canvas, antialias: true, alpha: true })
    this.renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2))

    this.renderer.toneMapping = ACESFilmicToneMapping
    this.renderer.shadowMap.enabled = true
    this.renderer.shadowMap.type = PCFShadowMap
    // Shadows only change with the exploded view, not with the camera or the measures.
    this.renderer.shadowMap.autoUpdate = false
    this.renderer.shadowMap.needsUpdate = true

    this.environment = createEnvironment(this.renderer)
    this.scene.environment = this.environment
    this.scene.environmentIntensity = 0.6
    this.scene.add(createKeyLight(), this.floor, this.model.root)
    this.camera.position.set(...HOME_VIEW)

    this.controls = new OrbitControls(this.camera, canvas)
    this.controls.enableDamping = !options.reducedMotion
    this.controls.enablePan = false
    // Slightly below the middle, to leave room for the buttons.
    this.controls.target.set(0, -0.25, 0)
    this.controls.minDistance = 5
    this.controls.maxDistance = 16
    // Never look from under the floor.
    this.controls.maxPolarAngle = Math.PI * 0.55
    this.controls.saveState()
    this.controls.addEventListener('change', this.requestRender)

    const { signal } = this.listeners
    canvas.addEventListener('pointerdown', this.onPointerDown, { signal })
    canvas.addEventListener('pointerup', this.onPointerUp, { signal })
    canvas.addEventListener('pointermove', this.onPointerMove, { signal })
    canvas.addEventListener('pointerleave', this.onPointerLeave, { signal })

    this.resizeObserver = new ResizeObserver(this.resize)
    this.resizeObserver.observe(canvas)
  }

  setTemperatures(temperatures: ReadonlyMap<ComponentKind, number | null>): void {
    // One message per second, but most of them change no visible color.
    const shown = [...temperatures].map(([kind, value]) => `${kind}:${value?.toFixed(0)}`).join()
    if (shown === this.shownTemperatures) return
    this.shownTemperatures = shown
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
    this.renderer.shadowMap.needsUpdate = true
    this.requestRender()
  }

  /** Draws again without any change, for labels that just appeared. */
  refresh(): void {
    this.requestRender()
  }

  resetView(): void {
    this.controls.reset()
    this.requestRender()
  }

  dispose(): void {
    if (this.frame !== null) cancelAnimationFrame(this.frame)
    this.listeners.abort()
    this.resizeObserver.disconnect()
    this.controls.dispose()
    this.model.dispose()
    this.floor.geometry.dispose()
    this.floor.material.dispose()
    this.environment.dispose()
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
    this.options.onRender(this.positionOf)
  }

  private readonly positionOf: LabelPosition = (kind) => {
    const point = this.model.anchorOf(kind)?.project(this.camera)
    if (!point) return null
    const { clientWidth, clientHeight } = this.canvas
    return { x: ((point.x + 1) / 2) * clientWidth, y: ((1 - point.y) / 2) * clientHeight }
  }

  private stepExplosion(): void {
    const remaining = this.explosionTarget - this.explosion
    if (remaining === 0) return
    this.explosion =
      Math.abs(remaining) < 0.005
        ? this.explosionTarget
        : this.explosion + remaining * EXPLOSION_SPEED
    this.model.setExplosion(this.explosion)
    this.renderer.shadowMap.needsUpdate = true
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

  private readonly onPointerMove = (event: PointerEvent): void => {
    if (event.buttons === 0) this.setHovered(this.pick(event))
  }

  private readonly onPointerLeave = (): void => {
    this.setHovered(null)
  }

  private setHovered(kind: ComponentKind | null): void {
    if (kind === this.hovered) return
    this.hovered = kind
    this.canvas.style.cursor = kind ? 'pointer' : ''
    this.options.onHover(kind)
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

/** Neutral studio light, computed once: gives reflections to the metal parts. */
function createEnvironment(renderer: WebGLRenderer): Texture {
  const generator = new PMREMGenerator(renderer)
  const room = new RoomEnvironment()
  const { texture } = generator.fromScene(room, 0.04)
  room.dispose()
  generator.dispose()
  return texture
}

function createKeyLight(): DirectionalLight {
  const light = new DirectionalLight('#ffffff', 2.4)
  light.position.set(3.5, 6, 7)
  light.castShadow = true
  light.shadow.mapSize.set(2048, 2048)
  light.shadow.normalBias = 0.02
  light.shadow.radius = 4
  const { camera } = light.shadow
  camera.left = camera.bottom = -5
  camera.right = camera.top = 5
  camera.far = 20
  return light
}

/** Half transparent, so that it works on the light and the dark theme. */
function createFloor(): Mesh<CircleGeometry, MeshStandardMaterial> {
  const material = new MeshStandardMaterial({
    color: '#6b7385',
    roughness: 0.9,
    transparent: true,
    opacity: 0.22,
  })
  const floor = new Mesh(new CircleGeometry(3.5, 96).rotateX(-Math.PI / 2), material)
  floor.position.y = -CASE_SIZE[1] / 2 - 0.2
  floor.receiveShadow = true
  return floor
}
