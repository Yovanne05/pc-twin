<script setup lang="ts">
import type { TwinStatus } from '@/features/hardware/useTwinState'
import AppIcon from '@/shared/ui/AppIcon.vue'

defineProps<{ status: TwinStatus }>()

const MESSAGES: Record<TwinStatus, { title: string; help: string }> = {
  waiting: { title: 'Connexion aux capteurs', help: 'Les mesures arrivent dans un instant.' },
  connected: { title: 'Aucun composant détecté', help: 'Le service répond, mais ne lit rien.' },
  disconnected: {
    title: 'Capteurs arrêtés',
    help: 'Ferme PC Twin, relance start.ps1 et accepte la demande de droits administrateur.',
  },
  incompatible: {
    title: 'Versions incompatibles',
    help: 'L’application et le service ne sont pas à la même version. Relance start.ps1.',
  },
}
</script>

<template>
  <div class="empty">
    <AppIcon name="plug" />
    <h2>{{ MESSAGES[status].title }}</h2>
    <p>{{ MESSAGES[status].help }}</p>
  </div>
</template>

<style scoped>
.empty {
  display: grid;
  align-content: center;
  justify-items: center;
  gap: 8px;
  height: 100%;
  padding: 24px;
  color: var(--text-muted);
  text-align: center;
}

h2 {
  color: var(--text);
  font-size: 1rem;
  font-weight: 600;
}
</style>
