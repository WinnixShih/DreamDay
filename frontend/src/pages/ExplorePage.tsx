import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { InsightsBanner } from '../components/dream/InsightsBanner'
import { PublicDreamCard } from '../components/dream/PublicDreamCard'
import { TagBadge } from '../components/dream/TagBadge'
import { Spinner } from '../components/ui/Spinner'
import { usePublicDreams } from '../hooks/usePublicDreams'
import { useResonate } from '../hooks/useResonate'
import { useUnresonate } from '../hooks/useUnresonate'
import { useCommunityInsights } from '../hooks/useCommunityInsights'

export function ExplorePage() {
  const { t } = useTranslation()
  const [activeTag, setActiveTag] = useState<string | undefined>()

  const { data: insights } = useCommunityInsights()
  const { data: dreams = [], isLoading } = usePublicDreams(activeTag)
  const resonateMutation = useResonate(activeTag)
  const unresonateMutation = useUnresonate(activeTag)

  const handleTagClick = (tag: string) => {
    setActiveTag((prev) => (prev === tag ? undefined : tag))
  }

  return (
    <div className="max-w-2xl mx-auto space-y-6 px-4 py-8">
      <h1 className="text-2xl font-bold text-dream-glow">{t('explore.title')}</h1>

      {insights && <InsightsBanner insights={insights} />}

      {/* Tag 篩選 */}
      {insights && insights.topTags.length > 0 && (
        <div className="flex flex-wrap gap-2">
          {activeTag && (
            <button
              onClick={() => setActiveTag(undefined)}
              className="text-xs text-dream-muted hover:text-dream-glow px-2"
            >
              {t('explore.clearFilter')}
            </button>
          )}
          {insights.topTags.map((tag) => (
            <TagBadge
              key={tag}
              tag={tag}
              onClick={() => handleTagClick(tag)}
              active={activeTag === tag}
            />
          ))}
        </div>
      )}

      {/* Feed */}
      {isLoading ? (
        <div className="flex justify-center py-12">
          <Spinner />
        </div>
      ) : dreams.length === 0 ? (
        <p className="text-dream-muted text-center py-12">{t('explore.empty')}</p>
      ) : (
        <div className="space-y-4">
          {dreams.map((dream) => (
            <PublicDreamCard
              key={dream.id}
              dream={dream}
              onResonate={(id) => resonateMutation.mutate(id)}
              isResonating={resonateMutation.isPending}
              onUnresonate={(id) => unresonateMutation.mutate(id)}
              isUnresonating={unresonateMutation.isPending}
              onTagClick={handleTagClick}
            />
          ))}
        </div>
      )}
    </div>
  )
}
