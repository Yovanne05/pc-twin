import { useEffect, useMemo, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { temperatureHistorySchema, type ShowHistoryRequest } from '../dtos/history.dto'
import { toHistoryView } from '../mappers/history.mapper'
import type { HistoryRange, HistoryView } from '../models/history.model'

/** The app records one measure per minute: asking more often would show nothing new. */
const REFRESH_MS = 60_000

/** ViewModel of the history screen. The previous curves stay visible while the next ones are read. */
export function useHistory(bridge: AppBridge) {
  const [range, setRange] = useState<HistoryRange>('HOUR')
  const [history, setHistory] = useState<HistoryView | null>(null)

  useEffect(
    () =>
      bridge.subscribe('HISTORY', (payload) => {
        const result = temperatureHistorySchema.safeParse(payload)
        if (result.success) setHistory(toHistoryView(result.data))
        else console.error('Unreadable history', result.error)
      }),
    [bridge],
  )

  useEffect(() => {
    const ask = () => bridge.send({ type: 'SHOW_HISTORY', range } satisfies ShowHistoryRequest)
    ask()
    const timer = setInterval(ask, REFRESH_MS)
    return () => clearInterval(timer)
  }, [bridge, range])

  return useMemo(
    () => ({ range, setRange, history, isLoading: history?.range !== range }),
    [range, history],
  )
}
