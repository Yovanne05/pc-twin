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
  DRIVE_WORN_OUT: (_, measured) => ({
    title: `Disque usé : il lui reste ${measured}\u00a0% de durée de vie`,
    advice:
      'Sauvegarde tes fichiers maintenant et prévois de le remplacer. Il peut encore durer, mais une panne devient plus probable.',
  }),
  DISK_ERRORS: (_, measured) => ({
    title: `${measured}\u00a0erreur(s) de disque en 7 jours`,
    advice:
      'Sauvegarde tes fichiers maintenant. Vérifie ensuite le câble du disque ou la fixation du SSD, puis remplace-le si ça continue.',
  }),
  HARDWARE_ERRORS: (_, measured) => ({
    title: `${measured}\u00a0erreur(s) matérielle(s) signalée(s) par Windows en 7 jours`,
    advice:
      'Un overclocking, un undervolt ou un profil XMP trop poussé est la cause la plus courante : reviens aux réglages d’origine du BIOS pour comparer.',
  }),
  BLUE_SCREENS: (_, measured) => ({
    title: `${measured}\u00a0écran(s) bleu(s) en 7 jours`,
    advice:
      'Mets à jour le pilote graphique et le BIOS. Regarde dans l’historique si le PC chauffait au même moment.',
  }),
  UNEXPECTED_SHUTDOWNS: (_, measured) => ({
    title: `${measured}\u00a0arrêts brutaux en 7 jours`,
    advice:
      'Si ce n’est ni une coupure de courant ni toi, regarde la température juste avant dans l’historique, puis l’alimentation et ses câbles.',
  }),
  DISPLAY_DRIVER_RESETS: (_, measured) => ({
    title: `Le pilote graphique a planté ${measured}\u00a0fois en 7 jours`,
    advice:
      'Réinstalle le pilote graphique en « installation propre » et enlève l’overclocking de la carte si tu en as un.',
  }),
  GPU_SLOWED_BY_HEAT: (_, measured) => ({
    title:
      measured === '0'
        ? 'La carte graphique ralentit à cause de la chaleur'
        : `La carte graphique ralentit à cause de la chaleur (${measured}\u00a0°C)`,
    advice: HEAT_ADVICE.GPU,
  }),
  GPU_SLOWED_BY_POWER_SUPPLY: () => ({
    title: 'La carte graphique est freinée par son alimentation',
    advice:
      'PC éteint, vérifie que ses câbles d’alimentation sont enfoncés à fond, avec un câble par prise. Si ça continue, l’alimentation est peut-être trop faible.',
  }),
  POWER_SUPPLY_TIGHT: (_, measured, threshold) => ({
    title: `Alimentation presque au maximum : ${measured}\u00a0W sur ${threshold}\u00a0W`,
    advice:
      'Le PC peut s’éteindre d’un coup en plein jeu. Compte l’alimentation dans ton prochain achat, surtout avant une carte graphique plus puissante.',
  }),
  GPU_LINK_REDUCED: (_, measured, threshold) => ({
    title: `Carte graphique branchée en x${measured} au lieu de x${threshold}`,
    advice:
      'Vérifie qu’elle est dans le premier port PCIe et bien enfoncée. Sur certaines cartes mères, un deuxième SSD prend une partie des lignes : dans ce cas, c’est normal.',
  }),
  POWER_SAVER_PLAN: () => ({
    title: 'Windows est en mode économie d’énergie',
    advice: 'Ce mode ralentit le processeur. Le mode équilibré suffit pour jouer.',
  }),
}
