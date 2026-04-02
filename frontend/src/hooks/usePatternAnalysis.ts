import { useMutation } from '@tanstack/react-query'
import { postPatternAnalysis } from '../api/dreams'

export function usePatternAnalysis() {
  return useMutation({
    mutationFn: (days: 7 | 30 | 90) => postPatternAnalysis(days),
  })
}
