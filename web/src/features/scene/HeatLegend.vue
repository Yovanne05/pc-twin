<script setup lang="ts">
import { HEAT_STOPS } from './heatColor'

const COLDEST = HEAT_STOPS[0].celsius
const HOTTEST = HEAT_STOPS[3].celsius
const gradient = `linear-gradient(to right, ${HEAT_STOPS.map(
  ({ celsius, hex }) => `${hex} ${((celsius - COLDEST) / (HOTTEST - COLDEST)) * 100}%`,
).join(', ')})`
</script>

<template>
  <div class="legend">
    <span>{{ COLDEST }} °C</span>
    <span class="scale" :style="{ background: gradient }" aria-hidden="true" />
    <span>{{ HOTTEST }} °C</span>
  </div>
</template>

<style scoped>
.legend {
  display: flex;
  align-items: center;
  gap: 8px;
  color: var(--text-muted);
  font-size: 0.75rem;
}

.scale {
  width: 160px;
  height: 8px;
  border-radius: 9999px;
}
</style>
