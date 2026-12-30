<script setup lang="ts">
import { computed } from 'vue'
import AppIcon from '@/shared/ui/AppIcon.vue'
import type { ComponentView, FindingView } from '../hardware.mapper'

const props = defineProps<{ findings: FindingView[]; components: ComponentView[] }>()
const emit = defineEmits<{ select: [componentId: string] }>()

/** "No problem" would be a lie about a part whose temperature is not read. */
const isCpuUnread = computed(() =>
  props.components.some(({ kind, temperature }) => kind === 'CPU' && temperature === null),
)
</script>

<template>
  <section aria-labelledby="findings-title">
    <h2 id="findings-title">Analyse</h2>
    <p v-if="findings.length === 0 && isCpuUnread" class="card warning">
      <AppIcon name="alert" />
      <span class="body">
        <strong>Analyse incomplète</strong>
        <span class="advice">La température du processeur n’est pas lue.</span>
      </span>
    </p>
    <p v-else-if="findings.length === 0" class="card ok">
      <AppIcon name="check" />
      <span class="body">
        <strong>Tout va bien</strong>
        <span class="advice">Aucun problème de température détecté.</span>
      </span>
    </p>
    <ul v-else>
      <li v-for="finding in findings" :key="finding.key">
        <button
          type="button"
          class="card"
          :class="finding.severity.toLowerCase()"
          @click="emit('select', finding.componentId)"
        >
          <AppIcon name="alert" />
          <span class="body">
            <strong>{{ finding.severity === 'CRITICAL' ? 'Critique' : 'Attention' }}</strong>
            <span>{{ finding.title }}</span>
            <span v-if="finding.advice" class="advice">{{ finding.advice }}</span>
          </span>
        </button>
      </li>
    </ul>
  </section>
</template>

<style scoped>
h2 {
  margin-bottom: 8px;
  font-size: 1rem;
  font-weight: 600;
}

ul {
  display: grid;
  gap: 8px;
}

.card {
  display: flex;
  gap: 12px;
  width: 100%;
  padding: 12px 16px;
  border: 1px solid currentcolor;
  border-radius: var(--radius-lg);
  background: var(--bg);
  text-align: left;
}

.body {
  display: grid;
  gap: 4px;
  color: var(--text);
}

.advice {
  color: var(--text-muted);
  font-size: 0.875rem;
}

.ok {
  color: var(--success);
}

.warning {
  color: var(--warning);
}

.critical {
  color: var(--danger);
}

.body strong {
  font-weight: 600;
}

button.card:hover strong {
  text-decoration: underline;
}
</style>
