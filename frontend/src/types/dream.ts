import { z } from 'zod'

export type DreamEmotion = 'Happy' | 'Peaceful' | 'Anxious' | 'Fearful' | 'Excited' | 'Neutral'
export type DreamType = 'Normal' | 'Nightmare' | 'LucidDream'

export interface Dream {
  id: string
  title: string
  content: string
  dreamDate: string
  emotion: DreamEmotion
  dreamType: DreamType
  analysis: string | null
  tags: string[]
  isPublic: boolean
  resonanceCount: number
  createdAt: string
  updatedAt: string
  isOwner: boolean
}

export const EMOTION_LABELS: Record<DreamEmotion, string> = {
  Happy: '快樂',
  Peaceful: '平靜',
  Anxious: '焦慮',
  Fearful: '恐懼',
  Excited: '興奮',
  Neutral: '中性',
}

export const DREAM_TYPE_LABELS: Record<DreamType, string> = {
  Normal: '普通夢境',
  Nightmare: '惡夢',
  LucidDream: '清醒夢',
}

export const EMOTIONS: DreamEmotion[] = ['Happy', 'Peaceful', 'Anxious', 'Fearful', 'Excited', 'Neutral']
export const DREAM_TYPES: DreamType[] = ['Normal', 'Nightmare', 'LucidDream']

export const dreamSchema = z.object({
  title: z.string().min(1, '請輸入標題').max(200, '標題最多 200 字'),
  content: z.string().min(1, '請輸入內容').max(50000, '內容過長'),
  dreamDate: z.string().min(1, '請選擇日期'),
  emotion: z.enum(['Happy', 'Peaceful', 'Anxious', 'Fearful', 'Excited', 'Neutral']),
  dreamType: z.enum(['Normal', 'Nightmare', 'LucidDream']),
})

export type DreamFormData = z.infer<typeof dreamSchema>

export interface PublicDream {
  id: string
  title: string
  content: string
  dreamDate: string
  emotion: DreamEmotion
  dreamType: DreamType
  tags: string[]
  resonanceCount: number
  hasResonated: boolean
}

export interface DreamStatsEntry {
  date: string
  emotionValue: number
  emotion: string
}

export interface DreamStats {
  entries: DreamStatsEntry[]
}

export interface CommunityInsights {
  topTags: string[]
  emotionDistribution: Record<string, number>
  dreamTypeDistribution: Record<string, number>
  totalPublicDreams: number
}

export interface PatternTheme {
  name: string
  count: number
  description: string
}

export interface PatternAnalysisResult {
  themes: PatternTheme[]
  emotionTrend: string
  insight: string
  dreamCount: number
  analyzedAt: string
}
