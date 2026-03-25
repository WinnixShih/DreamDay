import { useQuery } from '@tanstack/react-query'
import { getPublicDreams } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function usePublicDreams(tag?: string) {
  return useQuery({
    queryKey: dreamKeys.public(tag),
    queryFn: () => getPublicDreams(tag),
  })
}
