import type { DreamEmotion } from '../../types/dream'
import { EMOTION_LABELS } from '../../types/dream'

const emotionColours: Record<DreamEmotion, string> = {
  Happy: 'bg-yellow-500/20 text-yellow-300 border-yellow-500/30',
  Peaceful: 'bg-green-500/20 text-green-300 border-green-500/30',
  Anxious: 'bg-orange-500/20 text-orange-300 border-orange-500/30',
  Fearful: 'bg-red-500/20 text-red-300 border-red-500/30',
  Excited: 'bg-pink-500/20 text-pink-300 border-pink-500/30',
  Neutral: 'bg-gray-500/20 text-gray-300 border-gray-500/30',
}

export function EmotionBadge({ emotion }: { emotion: DreamEmotion }) {
  return (
    <span className={`text-xs px-2 py-0.5 rounded-full border ${emotionColours[emotion]}`}>
      {EMOTION_LABELS[emotion]}
    </span>
  )
}
