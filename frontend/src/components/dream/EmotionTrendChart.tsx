import { useState } from 'react'
import {
  LineChart,
  Line,
  XAxis,
  YAxis,
  Tooltip,
  ResponsiveContainer,
  CartesianGrid,
} from 'recharts'
import { useEmotionStats } from '../../hooks/useEmotionStats'
import { Spinner } from '../ui'

type Days = 7 | 30 | 90

const DAY_OPTIONS: { value: Days; label: string }[] = [
  { value: 7, label: '7天' },
  { value: 30, label: '30天' },
  { value: 90, label: '90天' },
]

const EMOTION_LABELS: Record<number, string> = {
  5: '😊 快樂',
  4: '😆 興奮',
  3: '😌 平靜',
  2: '😐 中性',
  1: '😰 焦慮',
  0: '😨 恐懼',
}

export function EmotionTrendChart() {
  const [days, setDays] = useState<Days>(30)
  const { data, isLoading } = useEmotionStats(days)

  const entries = data?.entries ?? []
  const hasEnoughData = entries.length >= 3

  return (
    <div className="bg-dream-surface border border-dream-border rounded-2xl p-5 mb-6 shadow-sm">
      <div className="flex items-center justify-between mb-4">
        <h2 className="text-dream-glow font-semibold text-sm">情緒趨勢</h2>
        <div className="flex gap-1.5">
          {DAY_OPTIONS.map(({ value, label }) => (
            <button
              key={value}
              onClick={() => setDays(value)}
              className={`px-3 py-1 rounded-full text-xs font-medium transition-all duration-200 ${
                days === value
                  ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text shadow-sm'
                  : 'text-dream-muted hover:text-dream-glow border border-dream-border/50'
              }`}
            >
              {label}
            </button>
          ))}
        </div>
      </div>

      {isLoading ? (
        <div className="flex justify-center py-8">
          <Spinner className="text-dream-glow h-6 w-6" />
        </div>
      ) : !hasEnoughData ? (
        <div className="text-center py-8">
          <p className="text-dream-muted text-sm">記錄更多夢境以查看趨勢</p>
          <p className="text-dream-muted/60 text-xs mt-1">至少需要 3 筆記錄</p>
        </div>
      ) : (
        <ResponsiveContainer width="100%" height={180}>
          <LineChart data={entries} margin={{ top: 5, right: 10, left: -20, bottom: 5 }}>
            <CartesianGrid strokeDasharray="3 3" stroke="#c0e9f0" strokeOpacity={0.4} />
            <XAxis
              dataKey="date"
              tick={{ fill: '#5a8a97', fontSize: 11 }}
              tickFormatter={(val: string) => val.slice(5)}
              tickLine={false}
              axisLine={false}
            />
            <YAxis
              domain={[0, 5]}
              ticks={[0, 1, 2, 3, 4, 5]}
              tickFormatter={(val: number) => EMOTION_LABELS[val]?.split(' ')[0] ?? ''}
              tick={{ fill: '#5a8a97', fontSize: 12 }}
              tickLine={false}
              axisLine={false}
            />
            <Tooltip
              contentStyle={{
                backgroundColor: '#ffffff',
                border: '1px solid #c0e9f0',
                borderRadius: '10px',
                fontSize: '12px',
                color: '#1a4d5e',
              }}
              formatter={(value) => [EMOTION_LABELS[value as number] ?? value, '情緒']}
              labelFormatter={(label) => `日期：${label}`}
            />
            <Line
              type="monotone"
              dataKey="emotionValue"
              stroke="#0088aa"
              strokeWidth={2}
              dot={{ fill: '#d4a5f5', r: 4, strokeWidth: 0 }}
              activeDot={{ r: 6, fill: '#0088aa' }}
            />
          </LineChart>
        </ResponsiveContainer>
      )}
    </div>
  )
}
