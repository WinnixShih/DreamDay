import type { Dream, DreamFormData, PublicDream, DreamStats, PatternAnalysisResult } from '../types/dream'
import client from './client'

export const getDreams = async (): Promise<Dream[]> => {
  const { data } = await client.get<Dream[]>('/dreams')
  return data
}

export const getDream = async (id: string): Promise<Dream> => {
  const { data } = await client.get<Dream>(`/dreams/${id}`)
  return data
}

export const createDream = async (body: DreamFormData): Promise<Dream> => {
  const { data } = await client.post<Dream>('/dreams', body)
  return data
}

export const updateDream = async (id: string, body: DreamFormData): Promise<Dream> => {
  const { data } = await client.put<Dream>(`/dreams/${id}`, body)
  return data
}

export const deleteDream = async (id: string): Promise<void> => {
  await client.delete(`/dreams/${id}`)
}

export const analyzeDream = async (id: string): Promise<Dream> => {
  const { data } = await client.post<Dream>(`/dreams/${id}/analyze`)
  return data
}

export const getPublicDreams = async (tag?: string): Promise<PublicDream[]> => {
  const { data } = await client.get<PublicDream[]>('/dreams/public', {
    params: tag ? { tag } : undefined,
  })
  return data
}

export const shareDream = async (id: string): Promise<Dream> => {
  const { data } = await client.post<Dream>(`/dreams/${id}/share`)
  return data
}

export const resonateDream = async (id: string): Promise<PublicDream> => {
  const { data } = await client.post<PublicDream>(`/dreams/${id}/resonate`)
  return data
}

export const unresonateDream = (id: string): Promise<PublicDream> =>
  client.delete<PublicDream>(`/dreams/${id}/resonate`).then(r => r.data)

export const getSimilarDreams = async (id: string): Promise<PublicDream[]> => {
  const { data } = await client.get<PublicDream[]>(`/dreams/${id}/similar`)
  return data
}

export const getDreamStats = async (days: number): Promise<DreamStats> => {
  const { data } = await client.get<DreamStats>('/dreams/stats', { params: { days } })
  return data
}

export async function postPatternAnalysis(days: 7 | 30 | 90): Promise<PatternAnalysisResult> {
  const res = await client.post<PatternAnalysisResult>('/dreams/pattern-analysis', { days })
  return res.data
}
