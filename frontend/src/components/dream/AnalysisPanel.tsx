import { useAnalyzeDream } from '../../hooks'
import { Button } from '../ui'

interface AnalysisPanelProps {
  dreamId: string
  analysis: string | null
}

export function AnalysisPanel({ dreamId, analysis }: AnalysisPanelProps) {
  const { mutate, isPending } = useAnalyzeDream(dreamId)

  if (analysis) {
    return (
      <div className="bg-dream-surface border border-dream-border rounded-xl p-5">
        <h3 className="text-dream-glow font-semibold mb-3">AI 分析</h3>
        <p className="text-dream-text whitespace-pre-wrap text-sm leading-relaxed">{analysis}</p>
      </div>
    )
  }

  return (
    <div className="bg-dream-surface border border-dream-border rounded-xl p-5 flex flex-col items-center gap-4">
      <p className="text-dream-muted text-sm">尚未進行 AI 分析</p>
      <Button
        variant="primary"
        onClick={() => mutate()}
        isLoading={isPending}
        disabled={isPending}
      >
        {isPending ? '分析中...' : '一鍵分析'}
      </Button>
    </div>
  )
}
