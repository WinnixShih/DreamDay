import type { DreamEmotion } from '../../types/dream'
import { EMOTION_LABELS } from '../../types/dream'

const emotionColours: Record<DreamEmotion, string> = {
  Happy:   'bg-yellow-100 text-yellow-700 border-yellow-300',
  Peaceful:'bg-cyan-100   text-cyan-700   border-cyan-300',
  Anxious: 'bg-orange-100 text-orange-700 border-orange-300',
  Fearful: 'bg-red-100    text-red-700    border-red-300',
  Excited: 'bg-pink-100   text-pink-700   border-pink-300',
  Neutral: 'bg-gray-100   text-gray-600   border-gray-300',
}

export function EmotionBadge({ emotion }: { emotion: DreamEmotion }) {
  return (
    <span className={`text-xs px-3 py-1 rounded-full border-2 font-semibold transition-transform hover:scale-105 ${emotionColours[emotion]}`}>
      {EMOTION_LABELS[emotion]}
    </span>
  )
}
