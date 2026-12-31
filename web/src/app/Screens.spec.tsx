import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createFakeBridge } from '@/test/fakeBridge'
// Same files as the C# contract tests.
import fixFixture from '../../../tests/fixtures/fix-state.json'
import gamesFixture from '../../../tests/fixtures/games-state.json'
import healthFixture from '../../../tests/fixtures/health-state.json'
import historyFixture from '../../../tests/fixtures/temperature-history.json'
import settingsFixture from '../../../tests/fixtures/settings-state.json'
import twinFixture from '../../../tests/fixtures/twin-state.json'
import { App } from './App'

async function open(name: string) {
  const fake = createFakeBridge()
  render(<App bridge={fake.bridge} />)
  const user = userEvent.setup()
  await user.click(screen.getByRole('button', { name }))
  return { ...fake, user }
}

beforeEach(() => {
  vi.spyOn(console, 'error').mockImplementation(() => undefined)
  vi.stubGlobal('matchMedia', () => ({ matches: false }))
  vi.stubGlobal(
    'ResizeObserver',
    class {
      observe = vi.fn()
      disconnect = vi.fn()
    },
  )
})

describe('health screen', () => {
  it('shows the crashes and turns a startup program off', async () => {
    const { receive, send, user } = await open('Santé')
    receive('HEALTH', healthFixture)

    expect(screen.getByText('Erreur matérielle')).toBeDefined()
    expect(screen.getByText(/57\s% de l’alimentation/)).toBeDefined()
    expect(screen.getAllByRole('switch')).toHaveLength(1)

    await user.click(screen.getByRole('switch', { name: 'Discord' }))
    expect(send).toHaveBeenLastCalledWith({
      type: 'SET_STARTUP_PROGRAM',
      id: 'user:Discord',
      isEnabled: false,
    })
  })

  it('sends the power supply only when it is plausible', async () => {
    const { receive, send, user } = await open('Santé')
    receive('HEALTH', { ...healthFixture, powerSupplyWatts: null })
    const field = screen.getByLabelText('Puissance de l’alimentation (W)')

    await user.type(field, '20{Enter}')
    expect(send).not.toHaveBeenCalled()

    await user.clear(field)
    await user.type(field, '750{Enter}')
    expect(send).toHaveBeenLastCalledWith({ type: 'SET_POWER_SUPPLY', watts: 750 })
  })

  it('places the crashes of the period under the curves', async () => {
    const { receive } = await open('Historique')
    receive('HISTORY', historyFixture)
    const at = historyFixture.from
    receive('HEALTH', {
      ...healthFixture,
      incidents: [
        { at, kind: 'BLUE_SCREEN' },
        { at: '2020-01-01T00:00:00Z', kind: 'DISK_ERROR' },
      ],
    })

    const crashes = screen.getByRole('list', { name: 'Pannes de la période' })
    expect(within(crashes).getAllByRole('listitem')).toHaveLength(1)
    expect(within(crashes).getByText(/Écran bleu/)).toBeDefined()
  })
})

describe('games screen', () => {
  it('shows the games, the advice and the comparison', async () => {
    const { receive, send, user } = await open('Jeux')
    receive('SETTINGS', settingsFixture)
    receive('GAMES', gamesFixture)

    expect(screen.getByRole('heading', { name: 'Le processeur en premier' })).toBeDefined()
    expect(screen.getByText(/Processeur, 82\s% du temps/)).toBeDefined()
    expect(screen.getByRole('row', { name: /Cyberpunk2077 104 → 118 \(\+14\)/ })).toBeDefined()
    // The images are not counted by default: the screen says how to turn them on.
    expect(screen.getByRole('button', { name: 'Ouvrir les réglages' })).toBeDefined()

    await user.click(screen.getByRole('button', { name: 'Arrêter la comparaison' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'CLEAR_CHANGE' })

    receive('GAMES', { ...gamesFixture, lastChange: null, comparisons: [] })
    await user.type(screen.getByLabelText('Ce que j’ai changé'), ' Profil XMP {Enter}')
    expect(send).toHaveBeenLastCalledWith({ type: 'MARK_CHANGE', label: 'Profil XMP' })
  })
})

describe('repairs', () => {
  function receiveFinding(receive: (type: 'TWIN_STATE', payload: unknown) => void, code: string) {
    const [first] = twinFixture.findings
    receive('TWIN_STATE', { ...twinFixture, findings: [{ ...first, code }] })
  }

  it('changes the screen, then keeps or undoes it', async () => {
    const { receive, send, user } = await open('Vue 3D')
    receiveFinding(receive, 'LOW_REFRESH_RATE')

    await user.click(screen.getByRole('button', { name: 'Passer à la fréquence maximale' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'APPLY_FIX', fix: 'REFRESH_RATE' })

    receive('FIX', fixFixture)
    await user.click(screen.getByRole('button', { name: 'Garder ce réglage' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'CONFIRM_FIX' })

    receive('FIX', { ...fixFixture, status: 'DONE' })
    await user.click(screen.getByRole('button', { name: 'Revenir en arrière' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'UNDO_FIX' })
  })

  it('asks before deleting files', async () => {
    const { receive, send, user } = await open('Vue 3D')
    receiveFinding(receive, 'STORAGE_ALMOST_FULL')

    await user.click(screen.getByRole('button', { name: 'Supprimer les fichiers temporaires' }))
    expect(send).not.toHaveBeenCalled()
    await user.click(screen.getByRole('button', { name: 'Annuler' }))
    expect(send).not.toHaveBeenCalled()

    await user.click(screen.getByRole('button', { name: 'Supprimer les fichiers temporaires' }))
    await user.click(screen.getByRole('button', { name: 'Supprimer' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'APPLY_FIX', fix: 'TEMPORARY_FILES' })
  })

  it('has no button for what needs a hand in the PC', async () => {
    const { receive } = await open('Vue 3D')
    receiveFinding(receive, 'GPU_LINK_REDUCED')

    expect(screen.queryByRole('button', { name: /Passer|Supprimer/ })).toBeNull()
  })
})
