import { useMutation, useQueryClient } from '@tanstack/react-query'
import { deleteDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useDeleteDream() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: deleteDream,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.all })
    },
  })
}
