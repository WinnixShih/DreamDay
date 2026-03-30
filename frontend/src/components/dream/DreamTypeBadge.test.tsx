import { render, screen } from '@testing-library/react'
import { describe, it, expect } from 'vitest'
import { DreamTypeBadge } from './DreamTypeBadge'
import type { DreamType } from '../../types/dream'
import { DREAM_TYPE_LABELS } from '../../types/dream'

describe('DreamTypeBadge', () => {
  const dreamTypes: DreamType[] = ['Normal', 'Nightmare', 'LucidDream']

  dreamTypes.forEach((dreamType) => {
    it(`renders correct Chinese label for "${dreamType}"`, () => {
      render(<DreamTypeBadge dreamType={dreamType} />)
      expect(screen.getByText(DREAM_TYPE_LABELS[dreamType])).toBeInTheDocument()
    })
  })

  it('renders "普通夢境" for Normal', () => {
    render(<DreamTypeBadge dreamType="Normal" />)
    expect(screen.getByText('普通夢境')).toBeInTheDocument()
  })

  it('renders "惡夢" for Nightmare', () => {
    render(<DreamTypeBadge dreamType="Nightmare" />)
    expect(screen.getByText('惡夢')).toBeInTheDocument()
  })

  it('renders "清醒夢" for LucidDream', () => {
    render(<DreamTypeBadge dreamType="LucidDream" />)
    expect(screen.getByText('清醒夢')).toBeInTheDocument()
  })
})
