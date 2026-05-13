import { Link } from 'react-router-dom'
import type { PublicDream } from '../../types/dream'
import { EmotionBadge } from './EmotionBadge'
import { DreamTypeBadge } from './DreamTypeBadge'
import { TagBadge } from './TagBadge'

interface PublicDreamCardProps {
  dream: PublicDream
  onResonate: (id: string) => void
  isResonating?: boolean
  onUnresonate: (id: string) => void
  isUnresonating?: boolean
  onTagClick?: (tag: string) => void
}

export function PublicDreamCard({ dream, onResonate, isResonating, onUnresonate, isUnresonating, onTagClick }: PublicDreamCardProps) {
  const isPending = isResonating || isUnresonating

  const handleResonateClick = () => {
    if (isPending) {
      return
    }
    if (dream.hasResonated) {
      onUnresonate(dream.id)
    } else {
      onResonate(dream.id)
    }
  }

  return (
    <div className="bg-dream-surface border border-dream-border rounded-xl p-5 space-y-3 shadow-sm hover:border-dream-accent hover:shadow-md transition-all duration-200">
      <div className="flex items-center gap-2 flex-wrap">
        <DreamTypeBadge dreamType={dream.dreamType} />
        <EmotionBadge emotion={dream.emotion} />
        {dream.tags.map((tag) => (
          <TagBadge key={tag} tag={tag} onClick={onTagClick ? () => onTagClick(tag) : undefined} />
        ))}
      </div>

      <Link to={`/dreams/${dream.id}`} className="block group">
        <h3 className="text-dream-glow font-semibold text-lg group-hover:underline">{dream.title}</h3>
        <p className="text-dream-text-soft text-sm line-clamp-3 mt-1">{dream.content}</p>
      </Link>

      <div className="flex items-center justify-between pt-1">
        <span className="text-dream-muted text-xs">{dream.dreamDate}</span>
        <button
          onClick={handleResonateClick}
          disabled={isPending}
          title={dream.hasResonated ? '取消共鳴' : '共鳴'}
          className={`flex items-center gap-1.5 text-sm transition-colors disabled:cursor-not-allowed ${
            dream.hasResonated
              ? 'text-dream-glow hover:text-dream-accent disabled:opacity-70'
              : 'text-dream-accent hover:text-dream-glow disabled:opacity-50'
          }`}
        >
          {dream.hasResonated ? '💜' : '🤍'} 共鳴 {dream.resonanceCount}
        </button>
      </div>
    </div>
  )
}
