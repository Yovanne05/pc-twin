<script setup lang="ts">
import type { ComponentView } from '../hardware.mapper'

defineProps<{ component: ComponentView }>()
</script>

<template>
  <div class="details">
    <p v-if="component.hasUnreadSensors" class="note">
      Certains capteurs ne sont pas lus. Vérifie que le pilote PawnIO est installé et que le service
      tourne en administrateur.
    </p>
    <p v-else-if="component.sensorGroups.length === 0" class="note">Aucun capteur lisible.</p>

    <section v-for="group in component.sensorGroups" :key="group.kind">
      <h3>{{ group.label }}</h3>
      <dl>
        <div v-for="sensor in group.main" :key="sensor.id">
          <dt>{{ sensor.name }}</dt>
          <dd>{{ sensor.value }}</dd>
        </div>
      </dl>
      <details v-if="group.others.length > 0">
        <summary>{{ group.others.length }} autres mesures</summary>
        <dl>
          <div v-for="sensor in group.others" :key="sensor.id">
            <dt>{{ sensor.name }}</dt>
            <dd>{{ sensor.value }}</dd>
          </div>
        </dl>
      </details>
    </section>
  </div>
</template>

<style scoped>
.details {
  display: grid;
  gap: 16px;
  padding: 16px;
  border-top: 1px solid var(--border);
  font-size: 0.875rem;
}

h3 {
  margin-bottom: 4px;
  font-size: 0.875rem;
  font-weight: 600;
}

dl div {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  padding: 4px 0;
}

dt {
  overflow-wrap: anywhere;
}

dt,
.note,
summary {
  color: var(--text-muted);
}

dd {
  flex: none;
}

summary {
  padding: 4px 0;
  border-radius: var(--radius);
  cursor: pointer;
}

summary:hover {
  color: var(--text);
}
</style>
