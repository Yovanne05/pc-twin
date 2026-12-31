import { useId } from 'react'
import { Button } from '@/shared/ui/Button'
import { ScreenSection } from '@/shared/ui/Screen'
import { Switch } from '@/shared/ui/Switch'
import type { StartupProgram } from '../models/health.model'
import styles from './HealthScreen.module.css'

interface StartupSectionProps {
  programs: StartupProgram[]
  onChange: (id: string, isEnabled: boolean) => void
  onOpenSettings: () => void
}

export function StartupSection({ programs, onChange, onOpenSettings }: StartupSectionProps) {
  const id = useId()
  const enabled = programs.filter(({ isEnabled }) => isEnabled).length
  return (
    <ScreenSection
      title="Programmes au démarrage"
      intro={`${enabled} sur ${programs.length} se lancent avec Windows. En couper un ne le désinstalle pas : tu peux toujours l’ouvrir à la main.`}
    >
      {programs.length > 0 && (
        <ul className={styles.list}>
          {programs.map((program, index) => (
            <li key={program.id}>
              <span id={`${id}-${index}`} className={styles.name}>
                {program.name}
              </span>
              {program.canChange ? (
                <Switch
                  labelledBy={`${id}-${index}`}
                  isOn={program.isEnabled}
                  onChange={(isEnabled) => onChange(program.id, isEnabled)}
                />
              ) : (
                <span className={styles.muted}>
                  {program.isEnabled ? 'Activé' : 'Désactivé'}, à changer dans Windows
                </span>
              )}
            </li>
          ))}
        </ul>
      )}
      <div className={styles.row}>
        <Button icon="open" onClick={onOpenSettings}>
          Ouvrir la liste de Windows
        </Button>
      </div>
    </ScreenSection>
  )
}
