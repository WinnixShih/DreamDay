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
        className="text-3xl font-bold mb-8 bg-gradient-to-r from-dream-glow to-dream-accent bg-clip-text text-transparent"
        style={{ fontFamily: "'Quicksand', sans-serif" }}
      >
        我的夢境
      </h1>
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
        {dreams.map((dream) => (
          <DreamCard key={dream.id} dream={dream} />
        ))}
      </div>
    </div>
  )
}
