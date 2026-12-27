import { useParams, useNavigate, Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useDream, useDeleteDream } from '../hooks'
import { Spinner, Button } from '../components/ui'
import { EmotionBadge } from '../components/dream/EmotionBadge'
import { DreamTypeBadge } from '../components/dream/DreamTypeBadge'
import { AnalysisPanel } from '../components/dream/AnalysisPanel'
import { TagList } from '../components/dream/TagList'
import { SimilarDreams } from '../components/dream/SimilarDreams'
import { CommentSection } from '../components/dream/CommentSection'
import { useShareDream } from '../hooks/useShareDream'
import { useSimilarDreams } from '../hooks/useSimilarDreams'
import { useFeatures } from '../hooks/useFeatures'

export function DreamDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const { t } = useTranslation()
  const { data: dream, isLoading, error } = useDream(id!)
  const { data: features } = useFeatures()
  const { mutate: deleteDream, isPending: isDeleting } = useDeleteDream()
  const shareMutation = useShareDream(id!)
  const { data: similar = [] } = useSimilarDreams(id!, dream?.isPublic ?? false)

  if (isLoading) {
    return (
      <div className="flex justify-center py-20">
        <Spinner className="text-dream-glow h-8 w-8" />
      </div>
    )
  }

  if (error || !dream) {
    return <div className="text-red-400 text-center py-20">{t('dreamDetail.notFound')}</div>
  }

  const handleDelete = () => {
    if (!window.confirm(t('dreamDetail.deleteConfirm'))) return
    deleteDream(dream.id, {
      onSuccess: () => navigate('/'),
    })
  }

  const canGenerateTags = Boolean(features?.aiAnalysis && dream.isOwner && !dream.isPublic)

  return (
    <div className="max-w-2xl mx-auto space-y-6">
      <div className="flex items-center justify-between">
        <Link to="/explore" className="text-dream-glow hover:text-dream-text text-sm">
          {t('common.back')}
        </Link>
        {dream.isOwner && (
          <div className="flex gap-2">
            <Link to={`/dreams/${dream.id}/edit`}>
              <Button variant="secondary">{t('common.edit')}</Button>
            </Link>
            <Button variant="danger" onClick={handleDelete} isLoading={isDeleting}>
              {t('common.delete')}
            </Button>
          </div>
        )}
      </div>

      <div className="bg-dream-surface border border-dream-border rounded-xl p-6 space-y-4">
        <div className="flex items-start justify-between gap-4">
          <h1 className="text-dream-text text-2xl font-bold">{dream.title}</h1>
          <span className="text-dream-muted text-sm shrink-0">{dream.dreamDate}</span>
        </div>
        <div className="flex gap-2">
          <EmotionBadge emotion={dream.emotion} />
          <DreamTypeBadge dreamType={dream.dreamType} />
        </div>
        <p className="text-dream-text whitespace-pre-wrap leading-relaxed">{dream.content}</p>
      </div>

      {/* Tags 區塊 */}
      {(dream.tags.length > 0 || canGenerateTags) && (
        <div className="space-y-2">
          <h3 className="text-dream-text-soft text-sm font-medium">{t('dreamDetail.tags')}</h3>
          <TagList
            tags={dream.tags}
            onGenerate={canGenerateTags ? () => shareMutation.mutate() : undefined}
            isGenerating={shareMutation.isPending}
          />
        </div>
      )}

      {/* 分享 Toggle — 僅限擁有者 */}
      {dream.isOwner && (
        <button
          onClick={() => shareMutation.mutate()}
          disabled={shareMutation.isPending}
          className={`flex items-center gap-2 text-sm px-4 py-2 rounded-lg border transition-colors ${
            dream.isPublic
              ? 'border-dream-accent text-dream-glow hover:bg-dream-primary/30'
              : 'border-dream-border text-dream-text-soft hover:border-dream-accent hover:text-dream-glow'
          }`}
        >
          {dream.isPublic ? t('dreamDetail.shared') : t('dreamDetail.private')}
        </button>
      )}

      <AnalysisPanel dreamId={dream.id} analysis={dream.analysis} />

      {dream.isPublic && <SimilarDreams dreams={similar} />}

      <CommentSection dreamId={dream.id} />
    </div>
  )
}
