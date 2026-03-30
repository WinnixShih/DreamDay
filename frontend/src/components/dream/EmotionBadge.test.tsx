import { render, screen } from '@testing-library/react'
import { describe, it, expect } from 'vitest'
import { EmotionBadge } from './EmotionBadge'
import type { DreamEmotion } from '../../types/dream'
import { EMOTION_LABELS } from '../../types/dream'

describe('EmotionBadge', () => {
  const emotions: DreamEmotion[] = ['Happy', 'Peaceful', 'Anxious', 'Fearful', 'Excited', 'Neutral']

  emotions.forEach((emotion) => {
    it(`renders correct Chinese label for "${emotion}"`, () => {
      render(<EmotionBadge emotion={emotion} />)
      expect(screen.getByText(EMOTION_LABELS[emotion])).toBeInTheDocument()
    })
  })

  it('renders "快樂" for Happy', () => {
    render(<EmotionBadge emotion="Happy" />)
    expect(screen.getByText('快樂')).toBeInTheDocument()
  })

  it('renders "平靜" for Peaceful', () => {
    render(<EmotionBadge emotion="Peaceful" />)
    expect(screen.getByText('平靜')).toBeInTheDocument()
  })

  it('renders "焦慮" for Anxious', () => {
    render(<EmotionBadge emotion="Anxious" />)
    expect(screen.getByText('焦慮')).toBeInTheDocument()
  })

  it('renders "恐懼" for Fearful', () => {
    render(<EmotionBadge emotion="Fearful" />)
    expect(screen.getByText('恐懼')).toBeInTheDocument()
  })

  it('renders "興奮" for Excited', () => {
    render(<EmotionBadge emotion="Excited" />)
    expect(screen.getByText('興奮')).toBeInTheDocument()
  })

  it('renders "中性" for Neutral', () => {
    render(<EmotionBadge emotion="Neutral" />)
    expect(screen.getByText('中性')).toBeInTheDocument()
  })
})
