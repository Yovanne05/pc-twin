<script setup lang="ts">
import { computed } from 'vue'
import type { TwinStatus } from '@/features/hardware/useTwinState'

const props = defineProps<{ status: TwinStatus; isDemo: boolean }>()

const LABELS: Record<TwinStatus, string> = {
  waiting: 'Connexion…',
  connected: 'En direct',
  disconnected: 'Capteurs arrêtés',
  incompatible: 'Versions incompatibles',
}
const label = computed(() => (props.isDemo ? 'Données de démonstration' : LABELS[props.status]))
</script>

<template>
  <p class="badge" :class="isDemo ? 'demo' : status" role="status">{{ label }}</p>
</template>

<style scoped>
.badge {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 4px 12px;
  border: 1px solid var(--border);
  border-radius: 9999px;
  background: var(--bg);
  color: var(--text-muted);
  font-size: 0.875rem;
}

.badge::before {
  width: 8px;
  height: 8px;
  border-radius: 9999px;
  background: currentcolor;
  content: '';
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
