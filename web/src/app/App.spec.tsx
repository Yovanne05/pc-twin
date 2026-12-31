import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createFakeBridge } from '@/test/fakeBridge'
// Same files as the C# contract tests.
import historyFixture from '../../../tests/fixtures/temperature-history.json'
import settingsFixture from '../../../tests/fixtures/settings-state.json'
import twinFixture from '../../../tests/fixtures/twin-state.json'
import updateFixture from '../../../tests/fixtures/update-state.json'
import { App } from './App'

function setup() {
  const fake = createFakeBridge()
  render(<App bridge={fake.bridge} />)
  return { ...fake, user: userEvent.setup() }
}

/** Tests run without WebGL: the 3D view fails here, and the rest of the page must not. */
describe('App', () => {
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

  it('keeps the measures when the 3D view is not available', () => {
    const { receive } = setup()

    receive('TWIN_STATE', twinFixture)

    expect(screen.getByText(/La vue 3D n’est pas disponible/)).toBeDefined()
    expect(screen.getByRole('button', { name: /AMD Ryzen 5 5600/ })).toBeDefined()
  })

  it('opens and closes the details of a component', async () => {
    const { receive, user } = setup()
    receive('TWIN_STATE', twinFixture)
    const card = screen.getByRole('button', { name: /AMD Ryzen 5 5600/ })

    await user.click(card)
    expect(card.getAttribute('aria-expanded')).toBe('true')
    expect(screen.getByText('Core (Tctl/Tdie)')).toBeDefined()

    await user.click(card)
    expect(screen.queryByText('Core (Tctl/Tdie)')).toBeNull()
  })

  it('selects the component of a finding', async () => {
    const { receive, user } = setup()
    receive('TWIN_STATE', twinFixture)

    await user.click(screen.getByRole('button', { name: /Attention/ }))

    expect(screen.getByText('Core (Tctl/Tdie)')).toBeDefined()
  })

  it('asks the app to turn the history off, and waits for its answer', async () => {
    const { receive, send, user } = setup()
    receive('SETTINGS', settingsFixture)
    await user.click(screen.getByRole('button', { name: 'Réglages' }))
    const toggle = screen.getByRole('switch', { name: 'Historique des mesures' })
    expect(toggle.getAttribute('aria-checked')).toBe('true')

    await user.click(toggle)

    expect(send).toHaveBeenCalledExactlyOnceWith({
      type: 'SET_SETTING',
      setting: 'HISTORY',
      isEnabled: false,
    })
    expect(toggle.getAttribute('aria-checked')).toBe('true')

    receive('SETTINGS', { ...settingsFixture, change: 'PENDING' })
    expect(toggle.hasAttribute('disabled')).toBe(true)

    receive('SETTINGS', { ...settingsFixture, change: 'CANCELLED' })
    expect(screen.getByText(/Autorisation refusée/)).toBeDefined()
    expect(toggle.hasAttribute('disabled')).toBe(false)
  })

  it('offers an update, asks the app to install it, and allows a retry after a refusal', async () => {
    const { receive, send, user } = setup()
    expect(screen.queryByRole('button', { name: 'Mettre à jour' })).toBeNull()

    receive('UPDATE', updateFixture)
    expect(screen.getByText('Version 0.3.0 disponible')).toBeDefined()
    await user.click(screen.getByRole('button', { name: 'Mettre à jour' }))
    expect(send).toHaveBeenCalledExactlyOnceWith({ type: 'INSTALL_UPDATE' })

    receive('UPDATE', { ...updateFixture, status: 'INSTALLING' })
    expect(screen.getByRole('button', { name: 'Mise à jour…' }).hasAttribute('disabled')).toBe(true)

    receive('UPDATE', { ...updateFixture, status: 'CANCELLED' })
    expect(screen.getByText(/Autorisation refusée/)).toBeDefined()
    expect(screen.getByRole('button', { name: 'Mettre à jour' })).toBeDefined()
  })

  it('shows the curves of the period asked by the user', async () => {
    const { receive, send, user } = setup()
    receive('SETTINGS', settingsFixture)
    await user.click(screen.getByRole('button', { name: 'Historique' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'SHOW_HISTORY', range: 'HOUR' })

    receive('HISTORY', historyFixture)
    expect(screen.getByRole('img', { name: /Courbes de température sur 1 heure/ })).toBeDefined()
    expect(screen.getByRole('row', { name: /AMD Ryzen 5 5600 48 °C 54 °C 71 °C/ })).toBeDefined()

    await user.click(screen.getByRole('button', { name: '1 mois' }))
    expect(send).toHaveBeenLastCalledWith({ type: 'SHOW_HISTORY', range: 'MONTH' })

    await user.click(screen.getByRole('button', { name: 'Vue 3D' }))
    expect(screen.queryByRole('table')).toBeNull()
  })

  it('leads to the settings when the history is off', async () => {
    const { receive, user } = setup()
    const history = { ...settingsFixture.history, isEnabled: false }
    receive('SETTINGS', { ...settingsFixture, history })
    await user.click(screen.getByRole('button', { name: 'Historique' }))
    receive('HISTORY', { ...historyFixture, series: [] })

    await user.click(screen.getByRole('button', { name: 'Ouvrir les réglages' }))

    expect(screen.getByRole('switch', { name: 'Historique des mesures' })).toBeDefined()
  })

  it('turns the heat alert off', async () => {
    const { receive, send, user } = setup()
    receive('SETTINGS', settingsFixture)
    await user.click(screen.getByRole('button', { name: 'Réglages' }))

    await user.click(screen.getByRole('switch', { name: 'Alerte de surchauffe' }))

    expect(send).toHaveBeenCalledExactlyOnceWith({ type: 'SET_HEAT_ALERT', isEnabled: false })
  })
})
