import { useMutation, useQueryClient } from '@tanstack/react-query'
import type { PublicDream } from '../types/dream'
import { resonateDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useResonate(tag?: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => resonateDream(id),
    onMutate: async (id: string) => {
      await queryClient.cancelQueries({ queryKey: dreamKeys.public(tag) })
      const previous = queryClient.getQueryData<PublicDream[]>(dreamKeys.public(tag))
      queryClient.setQueryData<PublicDream[]>(dreamKeys.public(tag), (old) =>
        old?.map((d) =>
          d.id === id ? { ...d, resonanceCount: d.resonanceCount + 1, hasResonated: true } : d
        )
      )
      return { previous }
    },
    onError: (_err, _id, context) => {
      if (context?.previous)
        queryClient.setQueryData(dreamKeys.public(tag), context.previous)
    },
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: dreamKeys.public(tag) })
    },
  })
}
