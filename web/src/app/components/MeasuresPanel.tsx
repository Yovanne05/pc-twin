import { FixButton } from '@/features/fixes/components/FixButton'
import { FixNotice } from '@/features/fixes/components/FixNotice'
import type { useFixes } from '@/features/fixes/hooks/useFixes'
import { FIX_BY_FINDING } from '@/features/fixes/lib/fixTexts'
import { ComponentList } from '@/features/hardware/components/ComponentList'
import { FindingList } from '@/features/hardware/components/FindingList'
import type { useTwinState } from '@/features/hardware/hooks/useTwinState'
import { EmptyState } from './EmptyState'

interface MeasuresPanelProps {
  twin: ReturnType<typeof useTwinState>
  fixes: ReturnType<typeof useFixes>
}

export function MeasuresPanel({ twin, fixes }: MeasuresPanelProps) {
  const { status, components, findings, selected, select } = twin
  const { fix, applyFix, confirmFix, undoFix } = fixes
  const isBusy = fix.status === 'RUNNING' || fix.status === 'WAITING_FOR_CONFIRMATION'
  return (
    <>
      <FixNotice fix={fix} onConfirm={confirmFix} onUndo={undoFix} />
      {components.length === 0 ? (
        <EmptyState status={status} />
      ) : (
        <>
          <FindingList
            findings={findings}
            components={components}
            onSelect={select}
            renderAction={({ code }) => {
              const kind = FIX_BY_FINDING[code]
              return kind && <FixButton kind={kind} isDisabled={isBusy} onApply={applyFix} />
            }}
          />
          <ComponentList
            components={components}
            selectedId={selected?.id ?? null}
            onSelect={select}
          />
        </>
      )}
    </>
  )
}
