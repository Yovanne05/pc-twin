import type { ComponentKind } from '../models/hardware.model'
import { HEAT_ADVICE, KIND_LABELS } from './hardwareTexts'

interface FindingText {
  title: string
  advice: string
}

export const HEAT_CODE = 'HIGH_TEMPERATURE'

/** What each rule of the app means. `measured` and `threshold` are the raw values of the finding. */
export const FINDING_TEXTS: Record<
  string,
  (kind: ComponentKind, measured: string, threshold: string) => FindingText
> = {
  [HEAT_CODE]: (kind, measured, threshold) => ({
    title: `${KIND_LABELS[kind]} à ${measured}\u00a0°C (seuil ${threshold}\u00a0°C)`,
    advice: HEAT_ADVICE[kind],
  }),
  STORAGE_ALMOST_FULL: (_, measured) => ({
    title: `Disque plein à ${measured}\u00a0%`,
    advice:
      'Libère de la place : un SSD presque plein ralentit, et Windows ne peut plus se mettre à jour. Commence par les jeux que tu n’utilises plus.',
  }),
  THERMAL_DRIFT: (kind, measured) => ({
    title: `${KIND_LABELS[kind]} : ${measured}\u00a0°C de plus qu’il y a 1 à 3 mois, à charge égale`,
    advice:
      'Dépoussière le boîtier et les ventilateurs. Si ça ne change rien, refais la pâte thermique. Une pièce nettement plus chaude qu’avant peut aussi l’expliquer.',
  }),
  LOW_REFRESH_RATE: (_, measured, threshold) => ({
    title: `Écran réglé à ${measured}\u00a0Hz, il accepte ${threshold}\u00a0Hz`,
    advice:
      'Dans Windows : Paramètres, Système, Affichage, Affichage avancé, puis choisis la fréquence la plus haute.',
  }),
  LOW_MEMORY_SPEED: (_, measured, threshold) => ({
    title: `Mémoire à ${measured}\u00a0MT/s, elle est prévue pour ${threshold}\u00a0MT/s`,
    advice:
      'Active le profil XMP ou EXPO dans le BIOS. Avec 4 barrettes, la vitesse maximale n’est pas toujours stable : si le PC plante ensuite, reviens au profil précédent.',
  }),
  RESIZABLE_BAR_OFF: () => ({
    title: 'Resizable BAR est désactivé',
    advice:
      'Dans le BIOS, active « Above 4G Decoding » puis « Re-Size BAR ». Tu peux gagner quelques images par seconde dans certains jeux.',
  }),
}
