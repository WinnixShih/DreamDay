import { useTranslation } from 'react-i18next'
import { useAnalyzeDream, useFeatures } from '../../hooks'
import { Button } from '../ui'

interface AnalysisPanelProps {
  dreamId: string
  analysis: string | null
}

export function AnalysisPanel({ dreamId, analysis }: AnalysisPanelProps) {
  const { t } = useTranslation()
  const { mutate, isPending } = useAnalyzeDream(dreamId)
  const { data: features } = useFeatures()

  if (analysis) {
    return (
      <div className="bg-dream-surface border border-dream-border rounded-xl p-5">
        <h3 className="text-dream-glow font-semibold mb-3">{t('analysis.title')}</h3>
        <p className="text-dream-text whitespace-pre-wrap text-sm leading-relaxed">{analysis}</p>
      </div>
    )
  }

  if (!features?.aiAnalysis) return null

  return (
    <div className="bg-dream-surface border border-dream-border rounded-xl p-5 flex flex-col items-center gap-4">
      <p className="text-dream-muted text-sm">{t('analysis.noAnalysis')}</p>
      <Button
        variant="primary"
        onClick={() => mutate()}
        isLoading={isPending}
        disabled={isPending}
      >
        {isPending ? t('analysis.analyzing') : t('analysis.analyze')}
      </Button>
    </div>
  )
}
