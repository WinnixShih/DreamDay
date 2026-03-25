import type { CommunityInsights } from '../types/dream'
import client from './client'

export const getCommunityInsights = async (): Promise<CommunityInsights> => {
  const { data } = await client.get<CommunityInsights>('/community/insights')
  return data
}
