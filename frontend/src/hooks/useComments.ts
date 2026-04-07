import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createComment, deleteComment, getComments } from '../api/comments'

export function useComments(dreamId: string) {
  return useQuery({
    queryKey: ['comments', dreamId],
    queryFn: () => getComments(dreamId),
  })
}

export function useCreateComment(dreamId: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (content: string) => createComment(dreamId, content),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['comments', dreamId] })
    },
  })
}

export function useDeleteComment(dreamId: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (commentId: string) => deleteComment(commentId),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['comments', dreamId] })
    },
  })
}
