import type { DreamType } from '../../types/dream'
import { DREAM_TYPE_LABELS } from '../../types/dream'

const typeColours: Record<DreamType, string> = {
  Normal:     'bg-blue-100   text-blue-700   border-blue-300',
  Nightmare:  'bg-red-100    text-red-700    border-red-300',
  LucidDream: 'bg-purple-100 text-purple-700 border-purple-300',
}

export function DreamTypeBadge({ dreamType }: { dreamType: DreamType }) {
  return (
    <span className={`text-xs px-3 py-1 rounded-full border-2 font-semibold transition-transform hover:scale-105 ${typeColours[dreamType]}`}>
      {DREAM_TYPE_LABELS[dreamType]}
    </span>
  )
}
