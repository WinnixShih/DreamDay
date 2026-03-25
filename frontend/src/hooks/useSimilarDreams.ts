import { useQuery } from '@tanstack/react-query'
import { getSimilarDreams } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useSimilarDreams(id: string, enabled: boolean) {
  return useQuery({
    queryKey: dreamKeys.similar(id),
    queryFn: () => getSimilarDreams(id),
    enabled,
  })
}
