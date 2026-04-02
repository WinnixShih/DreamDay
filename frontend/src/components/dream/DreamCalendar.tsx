import { useState, useMemo } from 'react'
import {
  startOfMonth,
  endOfMonth,
  eachDayOfInterval,
  getDay,
  format,
  addMonths,
  subMonths,
} from 'date-fns'
import type { Dream, DreamEmotion } from '../../types/dream'

const EMOTION_DOT_COLORS: Record<DreamEmotion, string> = {
  Happy: 'bg-yellow-300',
  Peaceful: 'bg-blue-300',
  Anxious: 'bg-orange-400',
  Fearful: 'bg-red-400',
  Excited: 'bg-pink-300',
  Neutral: 'bg-gray-400',
}

const WEEKDAY_LABELS = ['日', '一', '二', '三', '四', '五', '六']

interface DreamCalendarProps {
  dreams: Dream[]
  onDateClick: (dreamId: string) => void
}

export function DreamCalendar({ dreams, onDateClick }: DreamCalendarProps) {
  const [currentMonth, setCurrentMonth] = useState(() => new Date())

  const dreamsByDate = useMemo(() => {
    const map = new Map<string, Dream[]>()
    dreams.forEach((d) => {
      const key = d.dreamDate.slice(0, 10)
      if (!map.has(key)) map.set(key, [])
      map.get(key)!.push(d)
    })
    return map
  }, [dreams])

  const days = useMemo(() => {
    const start = startOfMonth(currentMonth)
    const end = endOfMonth(currentMonth)
    return eachDayOfInterval({ start, end })
  }, [currentMonth])

  const firstDayOfWeek = getDay(startOfMonth(currentMonth))

  const handlePrevMonth = () => setCurrentMonth((m) => subMonths(m, 1))
  const handleNextMonth = () => setCurrentMonth((m) => addMonths(m, 1))

  return (
    <div className="bg-white/5 border border-dream-border/30 rounded-2xl p-4">
      {/* Header */}
      <div className="flex items-center justify-between mb-4">
        <button
          onClick={handlePrevMonth}
          className="w-8 h-8 flex items-center justify-center rounded-full bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow transition-all duration-200"
          aria-label="上個月"
        >
          ‹
        </button>
        <span className="text-dream-text font-semibold text-base">
          {format(currentMonth, 'yyyy 年 M 月')}
        </span>
        <button
          onClick={handleNextMonth}
          className="w-8 h-8 flex items-center justify-center rounded-full bg-white/10 text-dream-muted hover:bg-white/20 hover:text-dream-glow transition-all duration-200"
          aria-label="下個月"
        >
          ›
        </button>
      </div>

      {/* Weekday headers */}
      <div className="grid grid-cols-7 mb-1">
        {WEEKDAY_LABELS.map((label) => (
          <div
            key={label}
            className="text-center text-xs text-dream-muted/60 font-medium py-1"
          >
            {label}
          </div>
        ))}
      </div>

      {/* Calendar grid */}
      <div className="grid grid-cols-7">
        {/* Empty cells before first day */}
        {Array.from({ length: firstDayOfWeek }).map((_, i) => (
          <div key={`empty-${i}`} className="min-h-12 min-w-0" />
        ))}

        {/* Day cells */}
        {days.map((day) => {
          const key = format(day, 'yyyy-MM-dd')
          const dayDreams = dreamsByDate.get(key)
          const hasDreams = !!dayDreams && dayDreams.length > 0
          const isToday = format(new Date(), 'yyyy-MM-dd') === key

          return (
            <div
              key={key}
              className={`min-h-12 min-w-0 p-1 rounded-lg flex flex-col items-center transition-all duration-200 ${
                hasDreams
                  ? 'cursor-pointer hover:bg-white/10 hover:scale-105'
                  : 'cursor-default'
              }`}
              onClick={() => {
                if (hasDreams) {
                  onDateClick(dayDreams[0].id)
                }
              }}
            >
              <span
                className={`text-xs font-medium mb-1 w-6 h-6 flex items-center justify-center rounded-full ${
                  isToday
                    ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text'
                    : hasDreams
                      ? 'text-dream-glow'
                      : 'text-dream-muted/50'
                }`}
              >
                {day.getDate()}
              </span>

              {hasDreams && (
                <div className="flex flex-wrap gap-0.5 justify-center">
                  {dayDreams.slice(0, 3).map((d, i) => (
                    <span
                      key={i}
                      className={`w-1.5 h-1.5 rounded-full ${EMOTION_DOT_COLORS[d.emotion]}`}
                    />
                  ))}
                  {dayDreams.length > 3 && (
                    <span className="text-dream-muted/60 text-[9px] leading-none mt-0.5">
                      +{dayDreams.length - 3}
                    </span>
                  )}
                </div>
              )}
            </div>
          )
        })}
      </div>
    </div>
  )
}
