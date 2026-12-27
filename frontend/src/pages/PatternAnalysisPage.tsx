import { useState } from 'react'
import axios from 'axios'
import { useTranslation } from 'react-i18next'
import { useFeatures, usePatternAnalysis } from '../hooks'
import { Spinner } from '../components/ui'
import type { PatternAnalysisResult } from '../types/dream'

type DayRange = 7 | 30 | 90

const DAY_OPTIONS: DayRange[] = [7, 30, 90]

function ResultPanel({ result }: { result: PatternAnalysisResult }) {
  const { t } = useTranslation()
  return (
    <div className="space-y-6 animate-fade-in-up">
      {/* Themes */}
      <div className="rounded-2xl bg-white/5 border border-dream-border/30 backdrop-blur-md p-6">
        <h2 className="text-lg font-semibold text-dream-glow mb-4">{t('patternAnalysis.themes')}</h2>
        {result.themes.length === 0 ? (
          <p className="text-dream-muted text-sm">{t('patternAnalysis.noThemes')}</p>
        ) : (
          <div className="space-y-4">
            {result.themes.map((theme, idx) => (
              <div
                key={idx}
                className="flex gap-4 items-start p-4 rounded-xl bg-white/5 border border-dream-border/20"
              >
                <div className="flex-shrink-0 flex items-center justify-center w-10 h-10 rounded-full bg-gradient-to-br from-dream-primary to-dream-accent text-dream-text font-bold text-sm shadow-md shadow-dream-primary/30">
                  {theme.count}
                </div>
                <div className="flex-1 min-w-0">
                  <p className="font-semibold text-dream-text">{theme.name}</p>
                  <p className="text-sm text-dream-muted mt-1 leading-relaxed">{theme.description}</p>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>

      {/* Emotion trend */}
      <div className="rounded-2xl bg-white/5 border border-dream-border/30 backdrop-blur-md p-6">
        <h2 className="text-lg font-semibold text-dream-glow mb-3">{t('patternAnalysis.emotionTrend')}</h2>
        <p className="text-dream-muted leading-relaxed">{result.emotionTrend}</p>
      </div>

      {/* Insight */}
      <div className="rounded-2xl bg-white/5 border border-dream-border/30 backdrop-blur-md p-6">
        <h2 className="text-lg font-semibold text-dream-glow mb-3">{t('patternAnalysis.insight')}</h2>
        <p className="text-dream-muted leading-relaxed">{result.insight}</p>
      </div>

      {/* Footer */}
      <p className="text-center text-dream-muted/80 text-xs">
        {t('patternAnalysis.footer', { count: result.dreamCount, date: new Date(result.analyzedAt).toLocaleString('zh-TW') })}
      </p>
    </div>
  )
}

export function PatternAnalysisPage() {
  const { t } = useTranslation()
  const [selectedDays, setSelectedDays] = useState<DayRange>(30)
  const { mutate, isPending, isError, error, data, reset } = usePatternAnalysis()
  const { data: features, isLoading: isLoadingFeatures } = useFeatures()

  const DAY_LABELS: Record<DayRange, string> = {
    7: t('patternAnalysis.days7'),
    30: t('patternAnalysis.days30'),
    90: t('patternAnalysis.days90'),
  }

  const insufficientDreams =
    isError &&
    axios.isAxiosError(error) &&
    error.response?.status === 400

  function handleAnalyze() {
    reset()
    mutate(selectedDays)
  }

  if (isLoadingFeatures) {
    return (
      <div className="flex justify-center py-16">
        <Spinner className="text-dream-glow h-10 w-10" />
      </div>
    )
  }

  if (!features?.aiAnalysis) {
    return <p className="text-center text-dream-muted py-16">{t('error.AI_UNAVAILABLE')}</p>
  }

  return (
    <div className="animate-fade-in-up max-w-2xl mx-auto">
      <h1
        className="text-3xl font-bold mb-6 bg-gradient-to-r from-dream-glow to-dream-accent bg-clip-text text-transparent"
        style={{ fontFamily: "'Quicksand', sans-serif" }}
      >
        {t('patternAnalysis.title')}
      </h1>

      {/* Range selector */}
      <div className="rounded-2xl bg-white/5 border border-dream-border/30 backdrop-blur-md p-6 mb-6">
        <p className="text-dream-muted text-sm mb-4">{t('patternAnalysis.hint')}</p>
        <div className="flex gap-2 flex-wrap mb-5">
          {DAY_OPTIONS.map((days) => (
            <button
              key={days}
              onClick={() => setSelectedDays(days)}
              className={`px-4 py-1.5 rounded-full text-sm font-medium transition-all duration-200 ${
                selectedDays === days
                  ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text shadow-md shadow-dream-primary/30'
                  : 'bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow border border-dream-border/30'
              }`}
            >
              {DAY_LABELS[days]}
            </button>
          ))}
        </div>
        <button
          onClick={handleAnalyze}
          disabled={isPending}
          className="w-full sm:w-auto px-6 py-2.5 bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text font-semibold rounded-xl hover:shadow-lg hover:shadow-dream-primary/40 hover:scale-105 transition-all duration-200 disabled:opacity-60 disabled:cursor-not-allowed disabled:hover:scale-100 disabled:hover:shadow-none"
        >
          {t('patternAnalysis.start')}
        </button>
      </div>

      {/* Loading */}
      {isPending && (
        <div className="flex flex-col items-center gap-4 py-16">
          <Spinner className="text-dream-glow h-10 w-10" />
          <p className="text-dream-muted text-sm">{t('patternAnalysis.loading')}</p>
        </div>
      )}

      {/* Error: insufficient dreams */}
      {insufficientDreams && (
        <div className="rounded-2xl bg-white/5 border border-amber-400/30 backdrop-blur-md p-6 text-center">
          <div className="text-4xl mb-3">🌙</div>
          <p className="text-dream-text font-semibold mb-2">{t('patternAnalysis.insufficientTitle')}</p>
          <p className="text-dream-muted text-sm leading-relaxed whitespace-pre-line">
            {t('patternAnalysis.insufficientBody')}
          </p>
        </div>
      )}

      {/* Error: other */}
      {isError && !insufficientDreams && (
        <div className="rounded-2xl bg-white/5 border border-red-400/30 backdrop-blur-md p-6 text-center">
          <p className="text-red-400 font-semibold">{t('patternAnalysis.error')}</p>
        </div>
      )}

      {/* Result */}
      {data && !isPending && <ResultPanel result={data} />}
    </div>
  )
}
