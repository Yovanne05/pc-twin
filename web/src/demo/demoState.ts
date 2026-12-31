import type { TwinState } from '@/features/hardware/dtos/twinState.dto'
import type { ComponentKind, SensorKind, Severity } from '@/features/hardware/models/hardware.model'

/** Made-up but plausible PC, to work on the interface in a browser without the desktop app. */
export function createDemoState(tick: number): TwinState {
  const wave = Math.sin(tick / 8)
  const cpuTemperature = 82 + wave * 7
  return {
    status: 'CONNECTED',
    snapshot: {
      protocolVersion: 2,
      capturedAt: new Date().toISOString(),
      components: [
        demoComponent('CPU', 'Processeur de démo', [
          ['TEMPERATURE', 'Core', cpuTemperature],
          ['LOAD', 'CPU Total', 65 + wave * 20],
          ['POWER', 'Package', 62 + wave * 10],
          ['CLOCK', 'Core #1', 4400 + wave * 50],
        ]),
        demoComponent('GPU', 'Carte graphique de démo', [
          ['TEMPERATURE', 'GPU Core', 64 + wave * 4],
          ['LOAD', 'GPU Core', 90 + wave * 8],
          ['POWER', 'GPU Package', 210 + wave * 20],
          ['FAN', 'GPU Fan 1', 1450 + wave * 120],
        ]),
        demoComponent('MOTHERBOARD', 'Carte mère de démo', [
          ['TEMPERATURE', 'VRM', 48 + wave * 2],
          ['FAN', 'CPU Fan', 1300 + wave * 150],
        ]),
        demoComponent('MEMORY', 'Mémoire de démo', [['LOAD', 'Memory', 54 + wave * 3]]),
        demoComponent('STORAGE', 'SSD de démo', [
          ['TEMPERATURE', 'Composite', 45 + wave * 2],
          ['LOAD', 'Used Space', 93],
          ['LIFE', 'Life', 97],
        ]),
      ],
      frames: [],
    },
    findings: [
      ...(cpuTemperature >= 85
        ? [demoFinding('HIGH_TEMPERATURE', 'WARNING', 'CPU', cpuTemperature, 85)]
        : []),
      demoFinding('STORAGE_ALMOST_FULL', 'WARNING', 'STORAGE', 93, 90),
      demoFinding('LOW_REFRESH_RATE', 'INFO', 'GPU', 60, 240),
    ],
  }
}

function demoFinding(
  code: string,
  severity: Severity,
  kind: ComponentKind,
  measuredValue: number,
  threshold: number,
) {
  return { code, severity, componentId: `demo/${kind}`, measuredValue, threshold }
}

function demoComponent(kind: ComponentKind, name: string, sensors: [SensorKind, string, number][]) {
  const id = `demo/${kind}`
  return {
    id,
    name,
    kind,
    sensors: sensors.map(([sensorKind, sensorName, value]) => ({
      id: `${id}/${sensorKind}/${sensorName}`,
      name: sensorName,
      kind: sensorKind,
      value,
    })),
  }
}
