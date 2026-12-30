import { ComponentList } from '@/features/hardware/components/ComponentList'
import { FindingList } from '@/features/hardware/components/FindingList'
import type { useTwinState } from '@/features/hardware/hooks/useTwinState'
import { EmptyState } from './EmptyState'

export function MeasuresPanel({ twin }: { twin: ReturnType<typeof useTwinState> }) {
  const { status, components, findings, selected, select } = twin
  if (components.length === 0) return <EmptyState status={status} />
  return (
    <>
      <FindingList findings={findings} components={components} onSelect={select} />
      <ComponentList components={components} selectedId={selected?.id ?? null} onSelect={select} />
    </>
  )
}
