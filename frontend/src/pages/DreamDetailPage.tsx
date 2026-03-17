import { useParams, useNavigate, Link } from 'react-router-dom'
import { useDream, useDeleteDream } from '../hooks'
import { Spinner, Button } from '../components/ui'
import { EmotionBadge } from '../components/dream/EmotionBadge'
import { DreamTypeBadge } from '../components/dream/DreamTypeBadge'
import { AnalysisPanel } from '../components/dream/AnalysisPanel'

export function DreamDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const { data: dream, isLoading, error } = useDream(id!)
  const { mutate: deleteDream, isPending: isDeleting } = useDeleteDream()

  if (isLoading) {
    return (
      <div className="flex justify-center py-20">
        <Spinner className="text-dream-glow h-8 w-8" />
      </div>
    )
  }

  if (error || !dream) {
    return <div className="text-red-400 text-center py-20">找不到該夢境</div>
  }

  const handleDelete = () => {
    if (!window.confirm('確定要刪除這個夢境嗎？')) return
    deleteDream(dream.id, {
      onSuccess: () => navigate('/'),
    })
  }

  return (
    <div className="max-w-2xl mx-auto space-y-6">
      <div className="flex items-center justify-between">
        <Link to="/" className="text-dream-glow/60 hover:text-dream-glow text-sm">
          ← 返回列表
        </Link>
        <div className="flex gap-2">
          <Link to={`/dreams/${dream.id}/edit`}>
            <Button variant="secondary">編輯</Button>
          </Link>
          <Button variant="danger" onClick={handleDelete} isLoading={isDeleting}>
            刪除
          </Button>
        </div>
      </div>

      <div className="bg-dream-surface border border-dream-border rounded-xl p-6 space-y-4">
        <div className="flex items-start justify-between gap-4">
          <h1 className="text-white text-2xl font-bold">{dream.title}</h1>
          <span className="text-dream-glow/60 text-sm shrink-0">{dream.dreamDate}</span>
        </div>
        <div className="flex gap-2">
          <EmotionBadge emotion={dream.emotion} />
          <DreamTypeBadge dreamType={dream.dreamType} />
        </div>
        <p className="text-gray-300 whitespace-pre-wrap leading-relaxed">{dream.content}</p>
      </div>

      <AnalysisPanel dreamId={dream.id} analysis={dream.analysis} />
    </div>
  )
}
