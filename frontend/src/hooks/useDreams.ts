import { useQuery } from '@tanstack/react-query'
import { getDreams } from '../api/dreams'
import { dreamKeys } from './queryKeys'

export function useDreams() {
  return useQuery({
    queryKey: dreamKeys.all,
    queryFn: getDreams,
  })
}
