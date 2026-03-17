import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useCreateDream() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: createDream,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.all })
    },
  })
}
