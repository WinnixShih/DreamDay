import { useState, useMemo } from 'react'
import { useDreams } from '../hooks'
import { DreamCard } from '../components/dream/DreamCard'
import { DreamCalendar } from '../components/dream/DreamCalendar'
import { EmotionTrendChart } from '../components/dream/EmotionTrendChart'
import { Spinner } from '../components/ui'
import { Link } from 'react-router-dom'
import type { DreamType } from '../types/dream'
import { DREAM_TYPE_LABELS } from '../types/dream'

type TimeRange = 'all' | 'week' | 'month'
type ViewMode = 'list' | 'calendar'

const TIME_RANGE_LABELS: Record<TimeRange, string> = {
  all: '全部',
  week: '本週',
  month: '本月',
}

const DREAM_TYPE_FILTERS: { value: DreamType | 'all'; label: string }[] = [
  { value: 'all', label: '全部類型' },
  { value: 'Normal', label: DREAM_TYPE_LABELS.Normal },
  { value: 'Nightmare', label: DREAM_TYPE_LABELS.Nightmare },
  { value: 'LucidDream', label: DREAM_TYPE_LABELS.LucidDream },
]

export function DreamListPage() {
  const { data: dreams, isLoading, error } = useDreams()
  const [timeRange, setTimeRange] = useState<TimeRange>('all')
  const [dreamType, setDreamType] = useState<DreamType | 'all'>('all')
  const [viewMode, setViewMode] = useState<ViewMode>('list')

  function handleDateClick(dreamId: string) {
    setViewMode('list')
    setTimeout(() => {
      const el = document.getElementById('dream-' + dreamId)
      if (!el) return
      const navbarHeight = 64
      const offset = 12
      const top = el.getBoundingClientRect().top + window.scrollY - navbarHeight - offset
      window.scrollTo({ top, behavior: 'smooth' })
    }, 100)
  }

  const filteredDreams = useMemo(() => {
    if (!dreams) return []

    let result = dreams

    if (timeRange !== 'all') {
      const now = new Date()
      const cutoff = new Date()
      if (timeRange === 'week') {
        cutoff.setDate(now.getDate() - 7)
      } else {
        cutoff.setDate(now.getDate() - 30)
      }
      result = result.filter((d) => new Date(d.dreamDate) >= cutoff)
    }

    if (dreamType !== 'all') {
      result = result.filter((d) => d.dreamType === dreamType)
    }

    return result
  }, [dreams, timeRange, dreamType])

  if (isLoading) {
    return (
      <div className="flex justify-center py-20">
        <Spinner className="text-dream-glow h-8 w-8" />
      </div>
    )
  }

  if (error) {
    return (
      <div className="text-red-500 text-center py-20 font-medium">載入失敗，請稍後再試</div>
    )
  }

  if (!dreams || dreams.length === 0) {
    return (
      <div className="text-center py-24">
        <div className="w-24 h-24 mx-auto mb-6 rounded-full bg-gradient-to-br from-dream-primary to-dream-accent opacity-30 blur-2xl" />
        <p className="text-dream-muted text-lg mb-2 font-medium">還沒有任何夢境記錄</p>
        <p className="text-dream-muted/60 text-sm mb-6">每一個夢都值得被記住</p>
        <Link
          to="/dreams/new"
          className="inline-block px-6 py-2.5 bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text font-semibold rounded-xl hover:shadow-lg hover:shadow-dream-primary/40 hover:scale-105 transition-all duration-200"
        >
          記錄第一個夢境
        </Link>
      </div>
    )
  }

  return (
    <div className="animate-fade-in-up">
      <h1
        className="text-3xl font-bold mb-6 bg-gradient-to-r from-dream-glow to-dream-accent bg-clip-text text-transparent"
        style={{ fontFamily: "'Quicksand', sans-serif" }}
      >
        我的夢境
      </h1>

      <EmotionTrendChart />

      {/* View mode tabs */}
      <div className="flex gap-2 flex-wrap mb-6">
        <button
          onClick={() => setViewMode('list')}
          className={`px-4 py-1.5 rounded-full text-sm font-medium transition-all duration-200 ${
            viewMode === 'list'
              ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text shadow-md shadow-dream-primary/30'
              : 'bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow border border-dream-border/30'
          }`}
        >
          列表
        </button>
        <button
          onClick={() => setViewMode('calendar')}
          className={`px-4 py-1.5 rounded-full text-sm font-medium transition-all duration-200 ${
            viewMode === 'calendar'
              ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text shadow-md shadow-dream-primary/30'
              : 'bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow border border-dream-border/30'
          }`}
        >
          日曆
        </button>
        <Link
          to="/my-dreams/patterns"
          className="px-3 py-1.5 rounded-full text-sm font-medium bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow border border-dream-border/30 transition-all duration-200"
        >
          模式分析
        </Link>
      </div>

      {/* Calendar mode */}
      {viewMode === 'calendar' && (
        <DreamCalendar dreams={dreams ?? []} onDateClick={handleDateClick} />
      )}

      {/* List mode */}
      {viewMode === 'list' && (
        <>
          {/* Filter chips */}
          <div className="flex flex-wrap gap-3 mb-8">
            <div className="flex gap-2">
              {(Object.keys(TIME_RANGE_LABELS) as TimeRange[]).map((range) => (
                <button
                  key={range}
                  onClick={() => setTimeRange(range)}
                  className={`px-3 py-1.5 rounded-full text-sm font-medium transition-all duration-200 ${
                    timeRange === range
                      ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text shadow-md shadow-dream-primary/30'
                      : 'bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow border border-dream-border/30'
                  }`}
                >
                  {TIME_RANGE_LABELS[range]}
                </button>
              ))}
            </div>

            <div className="w-px bg-dream-border/30 self-stretch hidden sm:block" />

            <div className="flex gap-2 flex-wrap">
              {DREAM_TYPE_FILTERS.map(({ value, label }) => (
                <button
                  key={value}
                  onClick={() => setDreamType(value)}
                  className={`px-3 py-1.5 rounded-full text-sm font-medium transition-all duration-200 ${
                    dreamType === value
                      ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text shadow-md shadow-dream-primary/30'
                      : 'bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow border border-dream-border/30'
                  }`}
                >
                  {label}
                </button>
              ))}
            </div>
          </div>

          {filteredDreams.length === 0 ? (
            <div className="text-center py-16">
              <p className="text-dream-muted text-lg">沒有符合條件的夢境</p>
              <p className="text-dream-muted/60 text-sm mt-2">試試調整篩選條件</p>
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
              {filteredDreams.map((dream) => (
                <div key={dream.id} id={`dream-${dream.id}`}>
                  <DreamCard dream={dream} />
                </div>
              ))}
            </div>
          )}
        </>
      )}
    </div>
  )
}
