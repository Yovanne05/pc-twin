export type IncidentKind =
  'UNEXPECTED_SHUTDOWN' | 'BLUE_SCREEN' | 'HARDWARE_ERROR' | 'DISPLAY_DRIVER_RESET' | 'DISK_ERROR'

export interface Incident {
  at: string
  kind: IncidentKind
}

export interface StartupProgram {
  id: string
  name: string
  isEnabled: boolean
  /** False when only an administrator can change it: Windows does it. */
  canChange: boolean
}

export interface HealthState {
  /** Last 30 days, most recent first. */
  incidents: Incident[]
  /** Highest use of the whole PC. Null without history. */
  peakWatts: number | null
  /** Written on the power supply: no PC can read it. */
  powerSupplyWatts: number | null
  startupPrograms: StartupProgram[]
}
