import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createFakeBridge } from '@/test/fakeBridge'
// Same file as the C# contract tests.
import twinFixture from '../../../tests/fixtures/twin-state.json'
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
})
