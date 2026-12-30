import js from '@eslint/js'
import reactHooks from 'eslint-plugin-react-hooks'
import { defineConfig, type Config } from 'eslint/config'
import tseslint from 'typescript-eslint'

/** Features never depend on each other's components, nor on the app shell. */
function forbidImports(folder: string, patterns: string[]): Config {
  return {
    files: [`src/${folder}/**`],
    rules: { 'no-restricted-imports': ['error', { patterns }] },
  }
}

export default defineConfig(
  { ignores: ['dist/**', 'coverage/**'] },
  js.configs.recommended,
  tseslint.configs.strictTypeChecked,
  reactHooks.configs.flat.recommended,
  {
    languageOptions: { parserOptions: { projectService: true } },
    rules: {
      '@typescript-eslint/restrict-template-expressions': ['error', { allowNumber: true }],
      '@typescript-eslint/no-confusing-void-expression': ['error', { ignoreArrowShorthand: true }],
      // Size is a signal to check, not an error.
      'max-lines': ['warn', { max: 300, skipBlankLines: true, skipComments: true }],
      'max-lines-per-function': ['warn', { max: 80, skipBlankLines: true, skipComments: true }],
      complexity: ['warn', 10],
    },
  },
  {
    files: ['src/**/*.spec.{ts,tsx}'],
    rules: { 'max-lines-per-function': 'off' },
  },
  forbidImports('features/scene', [
    '@/app/*',
    '@/features/*/components/*',
    '@/features/settings/*',
  ]),
  forbidImports('features/hardware', ['@/app/*', '@/features/scene/*', '@/features/settings/*']),
  forbidImports('features/settings', ['@/app/*', '@/features/scene/*', '@/features/hardware/*']),
  forbidImports('shared', ['@/app/*', '@/features/*']),
)
