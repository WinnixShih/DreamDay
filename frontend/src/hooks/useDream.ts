import { useQuery } from '@tanstack/react-query'
import { getDream } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useDream(id: string) {
  return useQuery({
    queryKey: dreamKeys.detail(id),
    queryFn: () => getDream(id),
    enabled: !!id,
  })
}
