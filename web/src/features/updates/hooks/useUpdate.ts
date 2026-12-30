import { useCallback, useEffect, useState } from 'react'
import type { AppBridge } from '@/shared/bridge/appBridge'
import { updateStateSchema, type InstallUpdateRequest } from '../dtos/update.dto'
import type { UpdateState } from '../models/update.model'

const NO_UPDATE: UpdateState = { status: 'NONE', version: null }

/** The app looks for updates by itself: the page only shows the result. */
export function useUpdate(bridge: AppBridge) {
  const [update, setUpdate] = useState(NO_UPDATE)

  useEffect(
    () =>
      bridge.subscribe('UPDATE', (payload) => {
        const result = updateStateSchema.safeParse(payload)
        if (result.success) setUpdate(result.data)
        else console.error('Unreadable update', result.error)
      }),
    [bridge],
  )

  const install = useCallback(() => {
    bridge.send({ type: 'INSTALL_UPDATE' } satisfies InstallUpdateRequest)
  }, [bridge])

  return { update, install }
}
