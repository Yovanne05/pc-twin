import js from '@eslint/js'
import reactHooks from 'eslint-plugin-react-hooks'
import { defineConfig, type Config } from 'eslint/config'
import tseslint from 'typescript-eslint'

/** What each folder must not import. Features only meet in `app`. */
const FORBIDDEN_IMPORTS: Record<string, string[]> = {
  'features/hardware': [
    '@/app/**',
    '@/features/health/**',
    '@/features/games/**',
    '@/features/fixes/**',
    '@/features/scene/**',
    '@/features/history/**',
    '@/features/settings/**',
    '@/features/updates/**',
  ],
  'features/history': [
    '@/app/**',
    '@/features/health/**',
    '@/features/games/**',
    '@/features/fixes/**',
    '@/demo/**',
    '@/features/scene/**',
    '@/features/settings/**',
    '@/features/updates/**',
    // The curves only know the models of the hardware.
    '@/features/hardware/*/*',
    '!@/features/hardware/models/*',
  ],
  'features/scene': [
    '@/app/**',
    '@/features/health/**',
    '@/features/games/**',
    '@/features/fixes/**',
    '@/demo/**',
    '@/features/history/**',
    '@/features/settings/**',
    '@/features/updates/**',
    // The scene only knows the models of the hardware.
    '@/features/hardware/*/*',
    '!@/features/hardware/models/*',
  ],
  'features/settings': [
    '@/app/**',
    '@/features/health/**',
    '@/features/games/**',
    '@/features/fixes/**',
    '@/demo/**',
    '@/features/hardware/**',
    '@/features/history/**',
    '@/features/scene/**',
    '@/features/updates/**',
  ],
  'features/updates': [
    '@/app/**',
    '@/features/health/**',
    '@/features/games/**',
    '@/features/fixes/**',
    '@/demo/**',
    '@/features/hardware/**',
    '@/features/history/**',
    '@/features/scene/**',
    '@/features/settings/**',
  ],
  'features/health': [
    '@/app/**',
    '@/demo/**',
    '@/features/fixes/**',
    '@/features/games/**',
    '@/features/hardware/**',
    '@/features/history/**',
    '@/features/scene/**',
    '@/features/settings/**',
    '@/features/updates/**',
  ],
  'features/games': [
    '@/app/**',
    '@/demo/**',
    '@/features/fixes/**',
    '@/features/hardware/**',
    '@/features/health/**',
    '@/features/history/**',
    '@/features/scene/**',
    '@/features/settings/**',
    '@/features/updates/**',
  ],
  'features/fixes': [
    '@/app/**',
    '@/demo/**',
    '@/features/games/**',
    '@/features/hardware/**',
    '@/features/health/**',
    '@/features/history/**',
    '@/features/scene/**',
    '@/features/settings/**',
    '@/features/updates/**',
  ],
  shared: ['@/app/**', '@/demo/**', '@/features/**'],
  app: [],
}

function forbidImports([folder, patterns]: [string, string[]]): Config[] {
  return [
    restrict(`src/${folder}/**`, patterns),
    // The messages of the app stop at the hooks: components only know the models.
    // The last matching rule wins, so the patterns of the folder are repeated.
    restrict(`src/${folder}/components/**`, [...patterns, '**/dtos/*']),
  ]
}

function restrict(files: string, patterns: string[]): Config {
  return { files: [files], rules: { 'no-restricted-imports': ['error', { patterns }] } }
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
  Object.entries(FORBIDDEN_IMPORTS).flatMap(forbidImports),
)
