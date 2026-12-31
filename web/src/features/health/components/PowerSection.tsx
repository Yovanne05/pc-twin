import { Button } from '@/shared/ui/Button'
import { FieldForm } from '@/shared/ui/FieldForm'
import { ScreenSection } from '@/shared/ui/Screen'
import { describePowerSupply } from '../lib/healthTexts'
import styles from './HealthScreen.module.css'

interface PowerSectionProps {
  peakWatts: number | null
  supplyWatts: number | null
  onChange: (watts: number | null) => void
}

export function PowerSection({ peakWatts, supplyWatts, onChange }: PowerSectionProps) {
  return (
    <ScreenSection
      title="Alimentation"
      intro="Le PC ne peut pas lire la puissance de son alimentation : elle est écrite sur son étiquette."
    >
      {peakWatts === null ? (
        <p>Active l’historique pour connaître le pic de consommation du PC.</p>
      ) : (
        <p>
          Pic estimé sur 30 jours : <strong>{peakWatts}&nbsp;W</strong> (processeur et carte
          graphique mesurés, 75&nbsp;W comptés pour le reste).{' '}
          {supplyWatts !== null && describePowerSupply(peakWatts, supplyWatts)}
        </p>
      )}
      <div className={styles.row}>
        <FieldForm
          key={supplyWatts}
          label="Puissance de l’alimentation (W)"
          submitLabel="Enregistrer"
          icon="check"
          type="number"
          min={150}
          max={3000}
          initialValue={supplyWatts === null ? '' : `${supplyWatts}`}
          onSubmit={(value) => onChange(Number(value))}
        />
        {supplyWatts !== null && (
          <Button icon="close" onClick={() => onChange(null)}>
            Effacer
          </Button>
        )}
      </div>
    </ScreenSection>
  )
}
