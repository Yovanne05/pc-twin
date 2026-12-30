import type { Severity } from '@/features/hardware/models/hardware.model'

/** What the scene shows about a part of the PC. */
export interface PartView {
  label: string
  temperature: number | null
  temperatureLabel: string
  severity: Severity | null
}
