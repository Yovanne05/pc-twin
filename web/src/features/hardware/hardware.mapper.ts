import type {
  ComponentKind,
  Finding,
  HardwareComponent,
  SensorKind,
  SensorReading,
  Severity,
} from './twinState.schema'

export interface SensorView {
  id: string
  name: string
  value: string
}

export interface ComponentView {
  id: string
  name: string
  kind: ComponentKind
  kindLabel: string
  /** Hottest sensor, in °C. Null when the component has no temperature sensor. */
  temperature: number | null
  temperatureLabel: string
  severity: Severity | null
  sensors: SensorView[]
}

export interface FindingView {
  key: string
  componentId: string
  severity: Severity
  title: string
  advice: string
}

const KIND_LABELS: Record<ComponentKind, string> = {
  CPU: 'Processeur',
  GPU: 'Carte graphique',
  MEMORY: 'Mémoire',
  MOTHERBOARD: 'Carte mère',
  STORAGE: 'Stockage',
}

const UNITS: Record<SensorKind, string> = {
  TEMPERATURE: '°C',
  LOAD: '%',
  POWER: 'W',
  FAN: 'tr/min',
  CLOCK: 'MHz',
}

const HEAT_ADVICE: Record<ComponentKind, string> = {
  CPU: 'Vérifie que le ventirad tourne et n’est pas plein de poussière. Si ça continue, refais la pâte thermique.',
  GPU: 'Vérifie les ventilateurs de la carte et l’arrivée d’air à l’avant du boîtier.',
  MEMORY: 'Vérifie la circulation d’air autour des barrettes, puis le profil XMP dans le BIOS.',
  MOTHERBOARD: 'Vérifie la circulation d’air dans le boîtier.',
  STORAGE: 'Vérifie que le dissipateur du SSD est bien posé et que l’air circule autour.',
}

export function toComponentView(component: HardwareComponent, findings: Finding[]): ComponentView {
  const temperature = hottest(component)
  return {
    id: component.id,
    name: component.name,
    kind: component.kind,
    kindLabel: KIND_LABELS[component.kind],
    temperature,
    temperatureLabel: temperature === null ? '–' : format('TEMPERATURE', temperature),
    severity: findings.find((finding) => finding.componentId === component.id)?.severity ?? null,
    sensors: component.sensors.map(toSensorView),
  }
}

export function toFindingView(finding: Finding, components: HardwareComponent[]): FindingView {
  const component = components.find((candidate) => candidate.id === finding.componentId)
  const base = {
    key: `${finding.code}:${finding.componentId}`,
    componentId: finding.componentId,
    severity: finding.severity,
  }
  if (finding.code !== 'HIGH_TEMPERATURE' || !component) {
    // A newer app can send a rule this page does not know yet: show it rather than hide it.
    return { ...base, title: `Problème détecté (${finding.code})`, advice: '' }
  }

  const measured = format('TEMPERATURE', finding.measuredValue)
  const threshold = format('TEMPERATURE', finding.threshold)
  return {
    ...base,
    title: `${KIND_LABELS[component.kind]} à ${measured} (seuil ${threshold})`,
    advice: HEAT_ADVICE[component.kind],
  }
}

function hottest(component: HardwareComponent): number | null {
  const values = component.sensors
    .filter((sensor) => sensor.kind === 'TEMPERATURE')
    .map((sensor) => sensor.value)
  return values.length === 0 ? null : Math.max(...values)
}

function toSensorView(sensor: SensorReading): SensorView {
  return { id: sensor.id, name: sensor.name, value: format(sensor.kind, sensor.value) }
}

function format(kind: SensorKind, value: number): string {
  return `${value.toFixed(0)} ${UNITS[kind]}`
}
