import { useQuery } from '@tanstack/react-query'
import { getFeatures } from '../api/features'
import { featureKeys } from './queryKeys'

export function useFeatures() {
  return useQuery({
    queryKey: featureKeys.all,
    queryFn: getFeatures,
    staleTime: Infinity,
  })
}
