import { useMutation, useQueryClient } from '@tanstack/react-query'
import { analyzeDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useAnalyzeDream(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: () => analyzeDream(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.detail(id) })
    },
  })
}
