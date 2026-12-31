export type ComponentKind = 'CPU' | 'GPU' | 'MEMORY' | 'MOTHERBOARD' | 'STORAGE'
export type SensorKind = 'TEMPERATURE' | 'LOAD' | 'POWER' | 'FAN' | 'CLOCK' | 'LIFE'
/** `INFO`: nothing is wrong, but the PC could do better. */
export type Severity = 'INFO' | 'WARNING' | 'CRITICAL'

/** `incompatible`: the app sent a message this page cannot read. */
export type TwinStatus = 'waiting' | 'connected' | 'disconnected' | 'incompatible'

export interface SensorView {
  id: string
  name: string
  value: string
}

export interface SensorGroupView {
  kind: SensorKind
  label: string
  /** The measures worth reading first; `others` is folded. */
  main: SensorView[]
  others: SensorView[]
}

export interface LoadView {
  label: string
  /** 0 to 100. */
  percent: number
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
  /** Only about the heat: a full drive does not make its temperature red. */
  severity: Severity | null
  load: LoadView | null
  sensorGroups: SensorGroupView[]
  /** Some sensors stay at zero: the driver or the administrator rights are missing. */
  hasUnreadSensors: boolean
}

export interface FindingView {
  key: string
  /** Name of the rule, to know which repair fits. */
  code: string
  componentId: string
  severity: Severity
  title: string
  advice: string
}
