import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { useAuth } from '../../context/useAuth'
import { useComments, useCreateComment, useDeleteComment } from '../../hooks/useComments'
import type { Comment } from '../../types/comment'
import { Spinner } from '../ui'

interface CommentSectionProps {
  dreamId: string
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
}

function CommentItem({
  comment,
  currentUserId,
  onDelete,
  isDeleting,
}: {
  comment: Comment
  currentUserId: string | null
  onDelete: (id: string) => void
  isDeleting: boolean
}) {
  const { t } = useTranslation()
  const initial = comment.userDisplayName.charAt(0).toUpperCase()
  const isOwner = currentUserId === comment.userId

  return (
    <div className="flex gap-3 py-3 border-b border-dream-border/30 last:border-0">
      <div className="w-8 h-8 rounded-full bg-gradient-to-br from-dream-primary to-dream-accent flex items-center justify-center text-sm font-bold text-dream-text shrink-0">
        {initial}
      </div>
      <div className="flex-1 min-w-0">
        <div className="flex items-center justify-between gap-2">
          <span className="text-dream-glow text-sm font-medium truncate">{comment.userDisplayName}</span>
          <span className="text-dream-muted text-xs shrink-0">{formatDate(comment.createdAt)}</span>
        </div>
        <p className="text-dream-text text-sm mt-1 break-words">{comment.content}</p>
      </div>
      {isOwner && (
        <button
          onClick={() => onDelete(comment.id)}
          disabled={isDeleting}
          className="text-dream-muted hover:text-red-400 text-xs shrink-0 self-start pt-1 transition-colors"
        >
          {t('common.delete')}
        </button>
      )}
    </div>
  )
}

export function CommentSection({ dreamId }: CommentSectionProps) {
  const { t } = useTranslation()
  const { user, isAuthenticated } = useAuth()
  const { data: comments = [], isLoading } = useComments(dreamId)
  const createMutation = useCreateComment(dreamId)
  const deleteMutation = useDeleteComment(dreamId)
  const [input, setInput] = useState('')

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    const content = input.trim()
    if (!content) return
    createMutation.mutate(content, {
      onSuccess: () => setInput(''),
    })
  }

  return (
    <div className="bg-dream-surface border border-dream-border rounded-xl p-5 space-y-4">
      <h3 className="text-dream-glow font-semibold">
        {t('comment.title', { count: comments.length })}
      </h3>

      {isLoading ? (
        <div className="flex justify-center py-4">
          <Spinner className="text-dream-glow h-5 w-5" />
        </div>
      ) : comments.length === 0 ? (
        <p className="text-dream-muted text-sm text-center py-4">
          {t('comment.empty')}
        </p>
      ) : (
        <div>
          {comments.map((c) => (
            <CommentItem
              key={c.id}
              comment={c}
              currentUserId={user?.id ?? null}
              onDelete={(id) => deleteMutation.mutate(id)}
              isDeleting={deleteMutation.isPending}
            />
          ))}
        </div>
      )}

      {isAuthenticated ? (
        <form onSubmit={handleSubmit} className="flex gap-2">
          <input
            value={input}
            onChange={(e) => setInput(e.target.value)}
            placeholder={t('comment.placeholder')}
            maxLength={500}
            className="flex-1 bg-dream-bg border border-dream-border rounded-lg px-3 py-2 text-sm text-dream-text placeholder-dream-muted focus:outline-none focus:border-dream-glow transition-colors"
          />
          <button
            type="submit"
            disabled={!input.trim() || createMutation.isPending}
            className="px-4 py-2 rounded-lg bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text text-sm font-medium disabled:opacity-40 hover:shadow-md hover:shadow-dream-primary/30 transition-all"
          >
            {createMutation.isPending ? t('comment.submitting') : t('comment.submit')}
          </button>
        </form>
      ) : (
        <p className="text-dream-muted text-sm text-center">
          <a href="/login" className="text-dream-glow hover:underline">{t('comment.loginLink')}</a>{t('comment.loginHint')}
        </p>
      )}
    </div>
  )
}
