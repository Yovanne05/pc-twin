import type { FixRequest } from '@/features/fixes/dtos/fix.dto'
import type { FixState } from '@/features/fixes/models/fix.model'
import type { GamesRequest } from '@/features/games/dtos/games.dto'
import type { GamesState } from '@/features/games/models/games.model'
import type { HealthRequest } from '@/features/health/dtos/health.dto'
import type { HealthState } from '@/features/health/models/health.model'
import type { ShowHistoryRequest } from '@/features/history/dtos/history.dto'
import type { HeatAlertRequest, SettingRequest } from '@/features/settings/dtos/settings.dto'
import type { SettingsState } from '@/features/settings/models/settings.model'
import type { AppBridge, AppMessageType } from '@/shared/bridge/appBridge'
import { createDemoGames } from './demoGames'
import { createDemoHealth } from './demoHealth'
import { createDemoHistory } from './demoHistory'
import { createDemoState } from './demoState'

const INTERVAL_MS = 1000

type DemoRequest =
  ShowHistoryRequest | SettingRequest | HeatAlertRequest | HealthRequest | GamesRequest | FixRequest

type Listener = (payload: unknown) => void

interface DemoStates {
  SETTINGS: SettingsState
  HEALTH: HealthState
  GAMES: GamesState
  FIX: FixState
}

type DemoChange = { [Type in keyof DemoStates]?: Partial<DemoStates[Type]> }

/** Plays the role of the desktop app, to work on the interface in a browser. */
export function createDemoBridge(): AppBridge {
  const listeners = new Map<AppMessageType, Set<Listener>>()
  const states = createDemoStates(Date.now())

  function publish(type: AppMessageType, payload: unknown) {
    for (const listener of listeners.get(type) ?? []) listener(payload)
  }

  return {
    isDemo: true,
    subscribe(type, listener) {
      if (type === 'TWIN_STATE') return playTwinStates(listener)

      const known = listeners.get(type) ?? new Set()
      listeners.set(type, known.add(listener))
      if (type in states) listener(states[type as keyof DemoStates])
      return () => known.delete(listener)
    },
    send(message) {
      const request = message as DemoRequest
      if (request.type === 'SHOW_HISTORY') {
        publish('HISTORY', createDemoHistory(request.range, Date.now()))
        return
      }

      const changes = answer(request, states)
      for (const type of Object.keys(changes) as (keyof DemoStates)[]) {
        const state = { ...states[type], ...changes[type] }
        Object.assign(states, { [type]: state })
        publish(type, state)
      }
    },
  }
}

function createDemoStates(now: number): DemoStates {
  return {
    SETTINGS: {
      isServiceAvailable: true,
      change: 'IDLE',
      history: { isEnabled: true, lastRecordedAt: new Date(now).toISOString(), sizeBytes: 45_000 },
      isHeatAlertEnabled: true,
      isFrameRateEnabled: true,
    },
    HEALTH: createDemoHealth(now),
    GAMES: createDemoGames(now),
    FIX: { kind: null, status: 'IDLE', canUndo: false, freedBytes: null },
  }
}

/** What the app would change for this request. */
function answer(request: Exclude<DemoRequest, ShowHistoryRequest>, states: DemoStates): DemoChange {
  switch (request.type) {
    case 'SET_HEAT_ALERT':
    case 'SET_SETTING':
      return { SETTINGS: answerSetting(request, states.SETTINGS) }
    case 'APPLY_FIX':
    case 'CONFIRM_FIX':
    case 'UNDO_FIX':
      return { FIX: answerFix(request) }
    case 'MARK_CHANGE':
      return {
        GAMES: {
          lastChange: { at: new Date().toISOString(), label: request.label },
          comparisons: [],
        },
      }
    case 'CLEAR_CHANGE':
      return { GAMES: { lastChange: null, comparisons: [] } }
    default:
      return { HEALTH: answerHealth(request, states.HEALTH) }
  }
}

function answerSetting(
  request: SettingRequest | HeatAlertRequest,
  { history }: SettingsState,
): Partial<SettingsState> {
  const { isEnabled } = request
  if (request.type === 'SET_HEAT_ALERT') return { isHeatAlertEnabled: isEnabled }
  return request.setting === 'HISTORY'
    ? { history: { ...history, isEnabled } }
    : { isFrameRateEnabled: isEnabled }
}

function answerFix(request: FixRequest): Partial<FixState> {
  if (request.type === 'CONFIRM_FIX') return { status: 'DONE' }
  if (request.type === 'UNDO_FIX') return { status: 'UNDONE', canUndo: false }

  const isForGood = request.fix === 'TEMPORARY_FILES'
  return {
    kind: request.fix,
    status: request.fix === 'REFRESH_RATE' ? 'WAITING_FOR_CONFIRMATION' : 'DONE',
    canUndo: !isForGood,
    freedBytes: isForGood ? 1_240_000_000 : null,
  }
}

function answerHealth(
  request: HealthRequest,
  { startupPrograms }: HealthState,
): Partial<HealthState> {
  switch (request.type) {
    case 'SET_POWER_SUPPLY':
      return { powerSupplyWatts: request.watts }
    case 'SET_STARTUP_PROGRAM':
      return {
        startupPrograms: startupPrograms.map((program) =>
          program.id === request.id ? { ...program, isEnabled: request.isEnabled } : program,
        ),
      }
    case 'OPEN_STARTUP_SETTINGS':
      return {}
  }
}

function playTwinStates(listener: Listener) {
  let tick = 0
  const send = () => listener(createDemoState(tick++))
  send()
  const timer = setInterval(send, INTERVAL_MS)
  return () => clearInterval(timer)
}
