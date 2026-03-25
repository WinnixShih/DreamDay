import type { PublicDream } from '../../types/dream'
import { DreamTypeBadge } from './DreamTypeBadge'
import { TagBadge } from './TagBadge'

interface SimilarDreamsProps {
  dreams: PublicDream[]
}

export function SimilarDreams({ dreams }: SimilarDreamsProps) {
  if (dreams.length === 0) return null

  return (
    <div className="space-y-3">
      <h3 className="text-gray-400 text-sm font-medium">也有人做過類似的夢</h3>
      {dreams.map((dream) => (
        <div key={dream.id} className="bg-surface border border-border rounded-lg p-4 space-y-2">
          <div className="flex items-center gap-2 flex-wrap">
            <DreamTypeBadge dreamType={dream.dreamType} />
            {dream.tags.map((tag) => (
              <TagBadge key={tag} tag={tag} />
            ))}
          </div>
          <p className="text-white text-sm font-medium">{dream.title}</p>
          <p className="text-gray-400 text-xs line-clamp-2">{dream.content}</p>
          <p className="text-purple-500 text-xs">💜 {dream.resonanceCount} 人共鳴</p>
        </div>
      ))}
    </div>
  )
}
