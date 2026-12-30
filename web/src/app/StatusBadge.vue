<script setup lang="ts">
import { computed } from 'vue'
import type { TwinStatus } from '@/features/hardware/useTwinState'

const props = defineProps<{ status: TwinStatus; isDemo: boolean }>()

const LABELS: Record<TwinStatus, string> = {
  waiting: 'Connexion aux capteurs…',
  connected: 'Mesures en direct',
  disconnected: 'Service de capteurs arrêté',
  incompatible: 'Versions incompatibles : mets à jour l’application et le service',
}
const label = computed(() => (props.isDemo ? 'Données de démonstration' : LABELS[props.status]))
</script>

<template>
  <p class="badge" :class="isDemo ? 'demo' : status" role="status">{{ label }}</p>
</template>

<style scoped>
.badge {
  color: var(--text-muted);
  font-size: 0.875rem;
}

.connected {
  color: var(--success);
}

.disconnected,
.demo {
  color: var(--warning);
}

.incompatible {
  color: var(--danger);
}
</style>
