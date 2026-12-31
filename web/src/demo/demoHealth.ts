import type { HealthState } from '@/features/health/models/health.model'

const HOUR = 3_600_000

/** Made-up crashes and programs. */
export function createDemoHealth(now: number): HealthState {
  const ago = (hours: number) => new Date(now - hours * HOUR).toISOString()
  return {
    incidents: [
      { at: ago(5), kind: 'DISPLAY_DRIVER_RESET' },
      { at: ago(24 * 12), kind: 'UNEXPECTED_SHUTDOWN' },
    ],
    peakWatts: 372,
    powerSupplyWatts: 650,
    startupPrograms: [
      { id: 'user:Chat', name: 'Messagerie de démo', isEnabled: true, canChange: true },
      { id: 'user:Launcher', name: 'Lanceur de jeux de démo', isEnabled: false, canChange: true },
      { id: 'machine:Audio', name: 'Pilote audio de démo', isEnabled: true, canChange: false },
    ],
  }
}
