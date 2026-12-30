import type { Finding, HardwareComponent, SensorReading } from '../dtos/twinState.dto'
import { GROUP_LABELS, HEAT_ADVICE, KIND_LABELS, UNITS } from '../lib/hardwareTexts'
import type {
  ComponentKind,
  ComponentView,
  FindingView,
  LoadView,
  SensorGroupView,
  SensorKind,
  SensorView,
} from '../models/hardware.model'

const GROUP_ORDER: SensorKind[] = ['TEMPERATURE', 'LOAD', 'FAN', 'POWER', 'CLOCK']
const MAIN_SENSORS = 4

/** The one load that sums up a component, by its LibreHardwareMonitor name. */
const MAIN_LOAD: Partial<Record<ComponentKind, { sensor: string; label: string }>> = {
  CPU: { sensor: 'CPU Total', label: 'Utilisation' },
  GPU: { sensor: 'GPU Core', label: 'Utilisation' },
  MEMORY: { sensor: 'Memory', label: 'Mémoire utilisée' },
  STORAGE: { sensor: 'Used Space', label: 'Espace utilisé' },
}

export function toComponentView(component: HardwareComponent, findings: Finding[]): ComponentView {
  const readable = component.sensors.filter(isRead)
  const temperature = hottest(readable)
  return {
    id: component.id,
    name: component.name,
    kind: component.kind,
    kindLabel: KIND_LABELS[component.kind],
    temperature,
    temperatureLabel: temperature === null ? '–' : format('TEMPERATURE', temperature),
    severity: findings.find((finding) => finding.componentId === component.id)?.severity ?? null,
    load: toLoadView(component),
    sensorGroups: toSensorGroups(component.kind, readable),
    hasUnreadSensors: readable.length < component.sensors.length,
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

/** A temperature, power or clock at zero is not a measure: it is what a missing driver looks like. */
function isRead({ kind, value }: SensorReading): boolean {
  return kind === 'LOAD' || kind === 'FAN' || value > 0
}

function toLoadView({ kind, sensors }: HardwareComponent): LoadView | null {
  const main = MAIN_LOAD[kind]
  const sensor = sensors.find((item) => item.kind === 'LOAD' && item.name === main?.sensor)
  if (!main || !sensor) return null
  return {
    label: main.label,
    percent: Math.min(100, Math.max(0, sensor.value)),
    value: format('LOAD', sensor.value),
  }
}

function toSensorGroups(component: ComponentKind, sensors: SensorReading[]): SensorGroupView[] {
  const mainLoad = MAIN_LOAD[component]?.sensor
  return GROUP_ORDER.flatMap((kind) => {
    const views = sensors
      .filter((sensor) => sensor.kind === kind)
      .sort((a, b) => Number(b.name === mainLoad) - Number(a.name === mainLoad))
      .map(toSensorView)
    if (views.length === 0) return []
    // Folding a single line would take as much room as showing it.
    const shown = views.length === MAIN_SENSORS + 1 ? views.length : MAIN_SENSORS
    return [
      { kind, label: GROUP_LABELS[kind], main: views.slice(0, shown), others: views.slice(shown) },
    ]
  })
}

function hottest(sensors: SensorReading[]): number | null {
  const values = sensors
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
