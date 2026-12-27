import { render, screen } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { AnalysisPanel } from './AnalysisPanel'
import { getFeatures } from '../../api/features'

vi.mock('../../api/features', () => ({ getFeatures: vi.fn() }))

function renderPanel(analysis: string | null) {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  render(
    <QueryClientProvider client={client}>
      <AnalysisPanel dreamId="abc" analysis={analysis} />
    </QueryClientProvider>
  )
  return client
}

describe('AnalysisPanel', () => {
  beforeEach(() => vi.clearAllMocks())

  it('shows the analyze button when AI is available', async () => {
    vi.mocked(getFeatures).mockResolvedValue({ aiAnalysis: true })
    renderPanel(null)
    expect(await screen.findByRole('button', { name: '一鍵分析' })).toBeInTheDocument()
  })

  it('hides the panel when AI is unavailable', async () => {
    vi.mocked(getFeatures).mockResolvedValue({ aiAnalysis: false })
    const client = renderPanel(null)
    await vi.waitFor(() => expect(client.getQueryData(['features'])).toEqual({ aiAnalysis: false }))
    expect(screen.queryByRole('button')).not.toBeInTheDocument()
  })

  it('still shows an existing analysis when AI is unavailable', () => {
    vi.mocked(getFeatures).mockResolvedValue({ aiAnalysis: false })
    renderPanel('existing analysis')
    expect(screen.getByText('existing analysis')).toBeInTheDocument()
  })
})
