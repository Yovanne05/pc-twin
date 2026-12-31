import { z } from 'zod'

/** Mirror of the C# `TwinState`. Both sides are tested against tests/fixtures/twin-state.json. */
const componentKindSchema = z.enum(['CPU', 'GPU', 'MEMORY', 'MOTHERBOARD', 'STORAGE'])
const sensorKindSchema = z.enum(['TEMPERATURE', 'LOAD', 'POWER', 'FAN', 'CLOCK', 'LIFE'])
const severitySchema = z.enum(['INFO', 'WARNING', 'CRITICAL'])

const sensorSchema = z.strictObject({
  id: z.string(),
  name: z.string(),
  kind: sensorKindSchema,
  value: z.number(),
})

const componentSchema = z.strictObject({
  id: z.string(),
  name: z.string(),
  kind: componentKindSchema,
  sensors: z.array(sensorSchema),
})

/** Images shown by a program during the last second. */
const frameRateSchema = z.strictObject({
  processId: z.number().int(),
  framesPerSecond: z.number().positive(),
  slowestMilliseconds: z.number().positive(),
})

const snapshotSchema = z.strictObject({
  protocolVersion: z.literal(2),
  capturedAt: z.iso.datetime({ offset: true }),
  components: z.array(componentSchema),
  frames: z.array(frameRateSchema),
})

const findingSchema = z.strictObject({
  code: z.string(),
  severity: severitySchema,
  componentId: z.string(),
  measuredValue: z.number(),
  threshold: z.number(),
})

export const twinStateSchema = z.strictObject({
  status: z.enum(['DISCONNECTED', 'CONNECTED']),
  snapshot: snapshotSchema.nullable(),
  findings: z.array(findingSchema),
})

export type HardwareComponent = z.infer<typeof componentSchema>
export type SensorReading = z.infer<typeof sensorSchema>
export type Finding = z.infer<typeof findingSchema>
export type TwinState = z.infer<typeof twinStateSchema>
