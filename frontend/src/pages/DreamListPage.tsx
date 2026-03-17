import { useDreams } from '../hooks'
import { DreamCard } from '../components/dream/DreamCard'
import { Spinner } from '../components/ui'
import { Link } from 'react-router-dom'

export function DreamListPage() {
  const { data: dreams, isLoading, error } = useDreams()

  if (isLoading) {
    return (
      <div className="flex justify-center py-20">
        <Spinner className="text-dream-glow h-8 w-8" />
      </div>
    )
  }

  if (error) {
    return (
      <div className="text-red-400 text-center py-20">載入失敗，請稍後再試</div>
    )
  }

  if (!dreams || dreams.length === 0) {
    return (
      <div className="text-center py-20">
        <p className="text-dream-glow/60 text-lg mb-4">還沒有任何夢境記錄</p>
        <Link to="/dreams/new" className="text-dream-glow hover:text-white underline">
          立即記錄你的第一個夢境
        </Link>
      </div>
    )
  }

  return (
    <div className="space-y-4">
      <h1 className="text-dream-glow text-2xl font-bold mb-6">我的夢境</h1>
      {dreams.map((dream) => (
        <DreamCard key={dream.id} dream={dream} />
      ))}
    </div>
  )
}
