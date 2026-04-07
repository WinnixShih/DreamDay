import type { Comment } from '../types/comment'
import client from './client'

export const getComments = async (dreamId: string): Promise<Comment[]> => {
  const { data } = await client.get<Comment[]>(`/dreams/${dreamId}/comments`)
  return data
}

export const createComment = async (dreamId: string, content: string): Promise<Comment> => {
  const { data } = await client.post<Comment>(`/dreams/${dreamId}/comments`, { content })
  return data
}

export const deleteComment = async (commentId: string): Promise<void> => {
  await client.delete(`/comments/${commentId}`)
}
