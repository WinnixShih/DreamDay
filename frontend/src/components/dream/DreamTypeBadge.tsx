import type { DreamType } from '../../types/dream'
import { DREAM_TYPE_LABELS } from '../../types/dream'

const typeColours: Record<DreamType, string> = {
  Normal: 'bg-blue-500/20 text-blue-300 border-blue-500/30',
  Nightmare: 'bg-red-700/20 text-red-400 border-red-700/30',
  LucidDream: 'bg-purple-500/20 text-purple-300 border-purple-500/30',
}

export function DreamTypeBadge({ dreamType }: { dreamType: DreamType }) {
  return (
    <span className={`text-xs px-2 py-0.5 rounded-full border ${typeColours[dreamType]}`}>
      {DREAM_TYPE_LABELS[dreamType]}
    </span>
  )
}
