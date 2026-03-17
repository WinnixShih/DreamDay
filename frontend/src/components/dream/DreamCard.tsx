import { Link } from 'react-router-dom'
import type { Dream } from '../../types/dream'
import { EmotionBadge } from './EmotionBadge'
import { DreamTypeBadge } from './DreamTypeBadge'

export function DreamCard({ dream }: { dream: Dream }) {
  return (
    <Link
      to={`/dreams/${dream.id}`}
      className="block bg-dream-surface border border-dream-border rounded-xl p-5 hover:border-dream-accent transition-colors"
    >
      <div className="flex items-start justify-between gap-4 mb-3">
        <h2 className="text-white font-semibold text-lg leading-tight">{dream.title}</h2>
        <span className="text-dream-glow/60 text-sm shrink-0">{dream.dreamDate}</span>
      </div>
      <div className="flex gap-2 mb-3">
        <EmotionBadge emotion={dream.emotion} />
        <DreamTypeBadge dreamType={dream.dreamType} />
      </div>
      <p className="text-gray-400 text-sm line-clamp-2">{dream.content}</p>
    </Link>
  )
}
