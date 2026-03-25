import { useMutation, useQueryClient } from '@tanstack/react-query'
import { shareDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useShareDream(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: () => shareDream(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.detail(id) })
      queryClient.invalidateQueries({ queryKey: dreamKeys.public() })
    },
  })
}
