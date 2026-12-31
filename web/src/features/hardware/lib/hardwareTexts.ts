import type { ComponentKind, SensorKind } from '../models/hardware.model'

export const KIND_LABELS: Record<ComponentKind, string> = {
  CPU: 'Processeur',
  GPU: 'Carte graphique',
  MEMORY: 'Mémoire',
  MOTHERBOARD: 'Carte mère',
  STORAGE: 'Stockage',
}

export const UNITS: Record<SensorKind, string> = {
  TEMPERATURE: '°C',
  LOAD: '%',
  POWER: 'W',
  FAN: 'tr/min',
  CLOCK: 'MHz',
  LIFE: '%',
}

export const GROUP_LABELS: Record<SensorKind, string> = {
  TEMPERATURE: 'Températures',
  LOAD: 'Utilisation',
  POWER: 'Consommation',
  FAN: 'Ventilateurs',
  CLOCK: 'Fréquences',
  LIFE: 'Durée de vie restante',
}

export const HEAT_ADVICE: Record<ComponentKind, string> = {
  CPU: 'Vérifie que le ventirad tourne et n’est pas plein de poussière. Si ça continue, refais la pâte thermique.',
  GPU: 'Vérifie les ventilateurs de la carte et l’arrivée d’air à l’avant du boîtier.',
  MEMORY: 'Vérifie la circulation d’air autour des barrettes, puis le profil XMP dans le BIOS.',
  MOTHERBOARD: 'Vérifie la circulation d’air dans le boîtier.',
  STORAGE: 'Vérifie que le dissipateur du SSD est bien posé et que l’air circule autour.',
}
