import client from './client'

export interface Features {
  aiAnalysis: boolean
}

export const getFeatures = async (): Promise<Features> => {
  const { data } = await client.get<Features>('/features')
  return data
}
