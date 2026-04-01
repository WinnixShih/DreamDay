import { Link } from 'react-router-dom'
import type { Dream } from '../../types/dream'
import { EmotionBadge } from './EmotionBadge'
import { DreamTypeBadge } from './DreamTypeBadge'

export function DreamCard({ dream }: { dream: Dream }) {
  return (
    <Link
      to={`/dreams/${dream.id}`}
      className="group relative block bg-white rounded-2xl p-6
        border-2 border-dream-border
        shadow-sm hover:shadow-xl hover:shadow-dream-primary/30
        hover:border-dream-accent hover:-translate-y-1 hover:scale-[1.02]
        transition-all duration-300 overflow-hidden"
    >
      {/* Hover gradient overlay */}
      <div className="absolute inset-0 bg-gradient-to-br from-dream-primary/5 to-dream-accent/5 opacity-0 group-hover:opacity-100 transition-opacity duration-300 rounded-2xl pointer-events-none" />

      <div className="flex items-start justify-between gap-4 mb-3">
        <h2 className="text-dream-text font-bold text-lg leading-tight group-hover:text-dream-glow transition-colors">
          {dream.title}
        </h2>
        <span className="px-3 py-1 bg-dream-primary/40 text-dream-glow text-xs rounded-full font-semibold whitespace-nowrap shrink-0">
          {dream.dreamDate}
        </span>
      </div>

      <div className="flex gap-2 mb-3 flex-wrap">
        <EmotionBadge emotion={dream.emotion} />
        <DreamTypeBadge dreamType={dream.dreamType} />
      </div>

      <p className="text-dream-muted text-sm line-clamp-2 group-hover:text-dream-text transition-colors">
        {dream.content}
      </p>

      <div className="mt-3 text-dream-glow text-xs font-semibold opacity-0 group-hover:opacity-100 transition-opacity duration-200">
        查看詳情 →
      </div>
    </Link>
  )
}
