import type { CommunityInsights } from '../../types/dream'
import { EMOTION_LABELS } from '../../types/dream'

interface InsightsBannerProps {
  insights: CommunityInsights
}

export function InsightsBanner({ insights }: InsightsBannerProps) {
  const topEmotion = Object.entries(insights.emotionDistribution)
    .sort(([, a], [, b]) => b - a)[0]

  return (
    <div className="bg-surface border border-border rounded-xl p-5 space-y-3">
      <h2 className="text-accent font-semibold text-sm uppercase tracking-wider">本週夢境脈動</h2>

      <div className="flex flex-wrap gap-2">
        {insights.topTags.slice(0, 8).map((tag) => (
          <span key={tag} className="bg-purple-950 text-purple-300 px-2.5 py-1 rounded-full text-xs">
            #{tag}
          </span>
        ))}
      </div>

      <div className="flex gap-6 text-sm text-gray-400">
        <span>
          共 <strong className="text-white">{insights.totalPublicDreams}</strong> 則公開夢境
        </span>
        {topEmotion && (
          <span>
            最多人感受到{' '}
            <strong className="text-white">
              {EMOTION_LABELS[topEmotion[0] as keyof typeof EMOTION_LABELS] ?? topEmotion[0]}
            </strong>
            {' '}（{Math.round(topEmotion[1] * 100)}%）
          </span>
        )}
      </div>
    </div>
  )
}
