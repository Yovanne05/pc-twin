import { useEffect, useMemo, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { gamesStateSchema, type GamesRequest } from '../dtos/games.dto'
import type { GamesState } from '../models/games.model'

/** ViewModel of the games screen. The app detects the games and keeps their summaries. */
export function useGames(bridge: AppBridge) {
  const [games, setGames] = useState<GamesState | null>(null)

  useEffect(
    () =>
      bridge.subscribe('GAMES', (payload) => {
        const result = gamesStateSchema.safeParse(payload)
        if (result.success) setGames(result.data)
        else console.error('Unreadable games', result.error)
      }),
    [bridge],
  )

  const actions = useMemo(() => {
    const send = (request: GamesRequest) => bridge.send(request)
    return {
      markChange: (label: string) => send({ type: 'MARK_CHANGE', label }),
      clearChange: () => send({ type: 'CLEAR_CHANGE' }),
    }
  }, [bridge])

  return { games, ...actions }
}
