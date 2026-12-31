import { useEffect, useMemo, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { fixStateSchema, type FixRequest } from '../dtos/fix.dto'
import type { FixKind, FixState } from '../models/fix.model'

const NO_FIX: FixState = { kind: null, status: 'IDLE', canUndo: false, freedBytes: null }

/** ViewModel of the repairs. The page can only name a repair: the app knows how to do it. */
export function useFixes(bridge: AppBridge) {
  const [fix, setFix] = useState(NO_FIX)

  useEffect(
    () =>
      bridge.subscribe('FIX', (payload) => {
        const result = fixStateSchema.safeParse(payload)
        if (result.success) setFix(result.data)
        else console.error('Unreadable repair', result.error)
      }),
    [bridge],
  )

  const actions = useMemo(() => {
    const send = (request: FixRequest) => bridge.send(request)
    return {
      applyFix: (kind: FixKind) => send({ type: 'APPLY_FIX', fix: kind }),
      confirmFix: () => send({ type: 'CONFIRM_FIX' }),
      undoFix: () => send({ type: 'UNDO_FIX' }),
    }
  }, [bridge])

  return { fix, ...actions }
}
