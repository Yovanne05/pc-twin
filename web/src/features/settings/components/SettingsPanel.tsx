import { AppIcon } from '@/shared/ui/AppIcon'
import type {
  HistoryState,
  SettingChange,
  SettingName,
  SettingsState,
} from '../models/settings.model'
import { SettingSwitch } from './SettingSwitch'
import styles from './SettingsPanel.module.css'

const CHANGE_MESSAGES: Record<SettingChange, string | null> = {
  IDLE: null,
  PENDING: 'Valide la demande d’autorisation de Windows pour appliquer le réglage.',
  CANCELLED: 'Autorisation refusée : le réglage n’a pas changé.',
  FAILED: 'Le réglage n’a pas pu être enregistré. Réessaie, ou réinstalle PC Twin.',
}

const DATE_FORMAT = new Intl.DateTimeFormat('fr-FR', { dateStyle: 'short', timeStyle: 'short' })
const SIZE_FORMAT = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 1 })

interface SettingsPanelProps {
  settings: SettingsState | null
  onChange: (setting: SettingName, isEnabled: boolean) => void
  onHeatAlertChange: (isEnabled: boolean) => void
  onClose: () => void
}

export function SettingsPanel(props: SettingsPanelProps) {
  const { settings, onChange, onHeatAlertChange, onClose } = props
  const message = settings && CHANGE_MESSAGES[settings.change]
  return (
    <>
      <header className={styles.header}>
        <button type="button" className={styles.back} onClick={onClose}>
          <AppIcon name="back" />
          Mesures
        </button>
        <h2>Réglages</h2>
      </header>

      {settings === null ? (
        <p className={styles.note}>Lecture des réglages…</p>
      ) : (
        <>
          {!settings.isServiceAvailable && (
            <p className={styles.note}>
              Le service de capteurs est introuvable. Réinstalle PC Twin pour changer les réglages.
            </p>
          )}
          <SettingSwitch
            title="Historique des mesures"
            description="Enregistre les températures, les ventilateurs, l’utilisation et la consommation chaque minute, dès l’allumage du PC. Les données restent sur ce PC, 12 mois au maximum."
            isOn={settings.history.isEnabled}
            isDisabled={!settings.isServiceAvailable || settings.change === 'PENDING'}
            onChange={(isOn) => onChange('HISTORY', isOn)}
          >
            <p>{describeHistory(settings.history)}</p>
          </SettingSwitch>
          <SettingSwitch
            title="Images par seconde en jeu"
            description="Compte les images des jeux DirectX grâce au suivi intégré à Windows, sans rien injecter dans le jeu. Un anti-triche peut quand même s’en méfier : coupe ce réglage avant un jeu en ligne si tu as un doute."
            isOn={settings.isFrameRateEnabled}
            isDisabled={!settings.isServiceAvailable || settings.change === 'PENDING'}
            onChange={(isOn) => onChange('FRAME_RATE', isOn)}
          />
          <SettingSwitch
            title="Alerte de surchauffe"
            description="Affiche une notification Windows quand un composant reste trop chaud plus de 30 secondes. En plein écran, Windows peut la masquer : un son te prévient quand même. PC Twin doit rester ouvert, même réduit."
            isOn={settings.isHeatAlertEnabled}
            isDisabled={false}
            onChange={onHeatAlertChange}
          />
          <p className={styles.note} role="status">
            {message}
          </p>
        </>
      )}
    </>
  )
}

function describeHistory({ lastRecordedAt, sizeBytes }: HistoryState): string {
  if (lastRecordedAt === null) return 'Aucune mesure enregistrée pour l’instant.'
  const date = DATE_FORMAT.format(new Date(lastRecordedAt))
  return `Dernière mesure : ${date} · ${SIZE_FORMAT.format(sizeBytes / 1_000_000)} Mo`
}
