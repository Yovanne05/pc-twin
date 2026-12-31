import { useCallback, useState } from 'react'

const HIDDEN = { width: 0, height: 0 }

/** Size of an element, kept up to date. Give the first value as `ref`. */
export function useElementSize() {
  const [size, setSize] = useState(HIDDEN)
  const ref = useCallback((element: HTMLElement | null) => {
    if (!element) return
    const observer = new ResizeObserver(([entry]) => {
      if (entry) setSize({ width: entry.contentRect.width, height: entry.contentRect.height })
    })
    observer.observe(element)
    return () => observer.disconnect()
  }, [])
  return [ref, size] as const
}
