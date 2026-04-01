import { describe, it, expect } from 'vitest'
import { dreamSchema } from './dream'

const validInput = {
  title: '美好的夢境',
  content: '今晚我夢見了一片寧靜的海洋。',
  dreamDate: '2026-03-30',
  emotion: 'Peaceful' as const,
  dreamType: 'Normal' as const,
}

describe('dreamSchema (Zod validation)', () => {
  describe('valid input', () => {
    it('passes with all valid fields', () => {
      expect(() => dreamSchema.parse(validInput)).not.toThrow()
    })

    it('returns parsed data with all fields intact', () => {
      const result = dreamSchema.parse(validInput)
      expect(result.title).toBe('美好的夢境')
      expect(result.content).toBe('今晚我夢見了一片寧靜的海洋。')
      expect(result.dreamDate).toBe('2026-03-30')
      expect(result.emotion).toBe('Peaceful')
      expect(result.dreamType).toBe('Normal')
    })

    it('accepts all valid emotion values', () => {
      const emotions = ['Happy', 'Peaceful', 'Anxious', 'Fearful', 'Excited', 'Neutral'] as const
      emotions.forEach((emotion) => {
        expect(() => dreamSchema.parse({ ...validInput, emotion })).not.toThrow()
      })
    })

    it('accepts all valid dreamType values', () => {
      const dreamTypes = ['Normal', 'Nightmare', 'LucidDream'] as const
      dreamTypes.forEach((dreamType) => {
        expect(() => dreamSchema.parse({ ...validInput, dreamType })).not.toThrow()
      })
    })
  })

  describe('invalid input — title', () => {
    it('fails when title is empty string', () => {
      const result = dreamSchema.safeParse({ ...validInput, title: '' })
      expect(result.success).toBe(false)
      if (!result.success) {
        const fields = result.error.issues.map((i) => i.path[0])
        expect(fields).toContain('title')
      }
    })

    it('fails when title exceeds 200 characters', () => {
      const longTitle = 'A'.repeat(201)
      const result = dreamSchema.safeParse({ ...validInput, title: longTitle })
      expect(result.success).toBe(false)
      if (!result.success) {
        const fields = result.error.issues.map((i) => i.path[0])
        expect(fields).toContain('title')
      }
    })

    it('passes when title is exactly 200 characters', () => {
      const maxTitle = 'A'.repeat(200)
      expect(() => dreamSchema.parse({ ...validInput, title: maxTitle })).not.toThrow()
    })
  })

  describe('invalid input — content', () => {
    it('fails when content is empty string', () => {
      const result = dreamSchema.safeParse({ ...validInput, content: '' })
      expect(result.success).toBe(false)
      if (!result.success) {
        const fields = result.error.issues.map((i) => i.path[0])
        expect(fields).toContain('content')
      }
    })
  })

  describe('invalid input — dreamDate', () => {
    it('fails when dreamDate is empty string', () => {
      const result = dreamSchema.safeParse({ ...validInput, dreamDate: '' })
      expect(result.success).toBe(false)
      if (!result.success) {
        const fields = result.error.issues.map((i) => i.path[0])
        expect(fields).toContain('dreamDate')
      }
    })
  })

  describe('invalid input — emotion', () => {
    it('fails when emotion is an invalid value', () => {
      const result = dreamSchema.safeParse({ ...validInput, emotion: 'Unknown' })
      expect(result.success).toBe(false)
      if (!result.success) {
        const fields = result.error.issues.map((i) => i.path[0])
        expect(fields).toContain('emotion')
      }
    })

    it('fails when emotion is an empty string', () => {
      const result = dreamSchema.safeParse({ ...validInput, emotion: '' })
      expect(result.success).toBe(false)
    })
  })

  describe('invalid input — dreamType', () => {
    it('fails when dreamType is an invalid value', () => {
      const result = dreamSchema.safeParse({ ...validInput, dreamType: 'Fantasy' })
      expect(result.success).toBe(false)
      if (!result.success) {
        const fields = result.error.issues.map((i) => i.path[0])
        expect(fields).toContain('dreamType')
      }
    })

    it('fails when dreamType is an empty string', () => {
      const result = dreamSchema.safeParse({ ...validInput, dreamType: '' })
      expect(result.success).toBe(false)
    })
  })
})
