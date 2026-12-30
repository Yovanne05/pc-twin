<script setup lang="ts">
import type { FindingView } from '../hardware.mapper'

defineProps<{ findings: FindingView[] }>()
const emit = defineEmits<{ select: [componentId: string] }>()
</script>

<template>
  <section class="findings" aria-labelledby="findings-title">
    <h2 id="findings-title">Analyse</h2>
    <p v-if="findings.length === 0" class="empty">Aucun problème de température détecté.</p>
    <ul v-else>
      <li v-for="finding in findings" :key="finding.key" :class="finding.severity.toLowerCase()">
        <button type="button" @click="emit('select', finding.componentId)">
          <strong>{{ finding.severity === 'CRITICAL' ? 'Critique' : 'Attention' }}</strong>
          {{ finding.title }}
        </button>
        <p v-if="finding.advice">{{ finding.advice }}</p>
      </li>
    </ul>
  </section>
</template>

<style scoped>
.findings {
  padding: 16px 12px;
  border-bottom: 1px solid var(--border);
}

h2 {
  margin-bottom: 8px;
  font-size: 1rem;
  font-weight: 600;
}

.empty,
p {
  color: var(--text-muted);
  font-size: 0.875rem;
}

li + li {
  margin-top: 12px;
}

button {
  padding: 0;
  border: 0;
  background: none;
  text-align: left;
}

button:hover {
  text-decoration: underline;
}

.warning strong {
  color: var(--warning);
}

.critical strong {
  color: var(--danger);
}
</style>
