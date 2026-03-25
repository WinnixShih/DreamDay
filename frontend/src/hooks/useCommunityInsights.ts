import { useQuery } from '@tanstack/react-query'
import { getCommunityInsights } from '../api/community'
import { dreamKeys } from './queryKeys'

export function useCommunityInsights() {
  return useQuery({
    queryKey: dreamKeys.insights(),
    queryFn: getCommunityInsights,
  })
}
