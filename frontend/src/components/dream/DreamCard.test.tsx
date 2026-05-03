import { render, screen } from '@testing-library/react'
import { describe, it, expect } from 'vitest'
import { MemoryRouter } from 'react-router-dom'
import { DreamCard } from './DreamCard'
import type { Dream } from '../../types/dream'

const mockDream: Dream = {
  id: 'test-id-001',
  title: '飛翔的夢境',
  content: '我夢見自己在天空中自由飛翔，感覺無比輕盈。',
  dreamDate: '2026-03-30',
  emotion: 'Excited',
  dreamType: 'LucidDream',
  analysis: null,
  tags: [],
  isPublic: false,
  resonanceCount: 0,
  createdAt: '2026-03-30T00:00:00Z',
  updatedAt: '2026-03-30T00:00:00Z',
  isOwner: true,
}

function renderWithRouter(ui: React.ReactElement) {
  return render(<MemoryRouter>{ui}</MemoryRouter>)
}

describe('DreamCard', () => {
  it('renders the dream title correctly', () => {
    renderWithRouter(<DreamCard dream={mockDream} />)
    expect(screen.getByText('飛翔的夢境')).toBeInTheDocument()
  })

  it('renders the dream date correctly', () => {
    renderWithRouter(<DreamCard dream={mockDream} />)
    expect(screen.getByText('2026-03-30')).toBeInTheDocument()
  })

  it('renders the EmotionBadge with correct label', () => {
    renderWithRouter(<DreamCard dream={mockDream} />)
    // Excited maps to "興奮"
    expect(screen.getByText('興奮')).toBeInTheDocument()
  })

  it('renders the DreamTypeBadge with correct label', () => {
    renderWithRouter(<DreamCard dream={mockDream} />)
    // LucidDream maps to "清醒夢"
    expect(screen.getByText('清醒夢')).toBeInTheDocument()
  })

  it('renders the dream content', () => {
    renderWithRouter(<DreamCard dream={mockDream} />)
    expect(screen.getByText('我夢見自己在天空中自由飛翔，感覺無比輕盈。')).toBeInTheDocument()
  })

  it('links to the correct dream detail page', () => {
    renderWithRouter(<DreamCard dream={mockDream} />)
    const link = screen.getByRole('link')
    expect(link).toHaveAttribute('href', '/dreams/test-id-001')
  })

  it('renders correctly with a different emotion and type', () => {
    const fearfulNightmare: Dream = {
      ...mockDream,
      id: 'test-id-002',
      title: '惡夢纏繞',
      emotion: 'Fearful',
      dreamType: 'Nightmare',
    }
    renderWithRouter(<DreamCard dream={fearfulNightmare} />)
    expect(screen.getByText('惡夢纏繞')).toBeInTheDocument()
    expect(screen.getByText('恐懼')).toBeInTheDocument()
    expect(screen.getByText('惡夢')).toBeInTheDocument()
  })
})
