import { useMutation, useQueryClient } from '@tanstack/react-query'
import { updateDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'
import type { DreamFormData } from '../types/dream'

export function useUpdateDream(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (data: DreamFormData) => updateDream(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.all })
      queryClient.invalidateQueries({ queryKey: dreamKeys.detail(id) })
    },
  })
}
