import type { PublicDream } from '../../types/dream'
import { EmotionBadge } from './EmotionBadge'
import { DreamTypeBadge } from './DreamTypeBadge'
import { TagBadge } from './TagBadge'

interface PublicDreamCardProps {
  dream: PublicDream
  onResonate: (id: string) => void
  isResonating?: boolean
  onTagClick?: (tag: string) => void
}

export function PublicDreamCard({ dream, onResonate, isResonating, onTagClick }: PublicDreamCardProps) {
  return (
    <div className="bg-surface border border-border rounded-xl p-5 space-y-3">
      <div className="flex items-center gap-2 flex-wrap">
        <DreamTypeBadge dreamType={dream.dreamType} />
        <EmotionBadge emotion={dream.emotion} />
        {dream.tags.map((tag) => (
          <TagBadge key={tag} tag={tag} onClick={onTagClick ? () => onTagClick(tag) : undefined} />
        ))}
      </div>

      <h3 className="text-white font-semibold text-lg">{dream.title}</h3>
      <p className="text-gray-300 text-sm line-clamp-3">{dream.content}</p>

      <div className="flex items-center justify-between pt-1">
        <span className="text-gray-500 text-xs">{dream.dreamDate}</span>
        <button
          onClick={() => onResonate(dream.id)}
          disabled={isResonating}
          className="flex items-center gap-1.5 text-purple-400 hover:text-purple-300 text-sm transition-colors disabled:opacity-50"
        >
          💜 共鳴 {dream.resonanceCount}
        </button>
      </div>
    </div>
  )
}
