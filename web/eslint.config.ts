import skipFormatting from '@vue/eslint-config-prettier/skip-formatting'
import { defineConfigWithVueTs, vueTsConfigs } from '@vue/eslint-config-typescript'
import pluginVue from 'eslint-plugin-vue'

export default defineConfigWithVueTs(
  { ignores: ['dist/**', 'coverage/**'] },
  pluginVue.configs['flat/recommended'],
  vueTsConfigs.strictTypeChecked,
  skipFormatting,
  {
    rules: {
      'vue/no-v-html': 'error',
      '@typescript-eslint/restrict-template-expressions': ['error', { allowNumber: true }],
      // Size is a signal to check, not an error.
      'max-lines': ['warn', { max: 300, skipBlankLines: true, skipComments: true }],
      'max-lines-per-function': ['warn', { max: 60, skipBlankLines: true, skipComments: true }],
      complexity: ['warn', 10],
    },
  },
  {
    files: ['src/**/*.spec.ts'],
    rules: { 'max-lines-per-function': 'off' },
  },
  {
    // Features never depend on each other's internals, nor on the app shell.
    files: ['src/features/scene/**'],
    rules: {
      'no-restricted-imports': [
        'error',
        { patterns: ['@/app/*', '@/features/hardware/components/*'] },
      ],
    },
  },
  {
    files: ['src/features/hardware/**'],
    rules: { 'no-restricted-imports': ['error', { patterns: ['@/app/*', '@/features/scene/*'] }] },
  },
  {
    files: ['src/shared/**'],
    rules: { 'no-restricted-imports': ['error', { patterns: ['@/app/*', '@/features/*'] }] },
  },
)
