export type ComponentKind = 'CPU' | 'GPU' | 'MEMORY' | 'MOTHERBOARD' | 'STORAGE'
export type SensorKind = 'TEMPERATURE' | 'LOAD' | 'POWER' | 'FAN' | 'CLOCK'
export type Severity = 'WARNING' | 'CRITICAL'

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
  severity: Severity | null
  load: LoadView | null
  sensorGroups: SensorGroupView[]
  /** Some sensors stay at zero: the driver or the administrator rights are missing. */
  hasUnreadSensors: boolean
}

export interface FindingView {
  key: string
  componentId: string
  severity: Severity
  title: string
  advice: string
}
