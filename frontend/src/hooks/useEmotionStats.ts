import { useQuery } from '@tanstack/react-query'
import { getDreamStats } from '../api/dreams'

export const useEmotionStats = (days: number) =>
  useQuery({
    queryKey: ['dreamStats', days],
    queryFn: () => getDreamStats(days),
  })
