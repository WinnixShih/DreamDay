import axios, { type InternalAxiosRequestConfig } from 'axios'

let accessToken: string | null = null

export function setAccessToken(token: string | null) {
  accessToken = token
}

export const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' },
  withCredentials: true,
})

// Request interceptor: attach bearer token
api.interceptors.request.use((config) => {
  if (accessToken) {
    config.headers.Authorization = `Bearer ${accessToken}`
  }
  return config
})

interface RetryConfig extends InternalAxiosRequestConfig {
  _retry?: boolean
}

// Response interceptor: 401 → try silent refresh, else redirect to /login
api.interceptors.response.use(
  (response) => response,
  async (error: unknown) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      const config = error.config as RetryConfig | undefined
      if (config && !config._retry) {
        config._retry = true
        try {
          const res = await api.post<{ token: string }>('/auth/refresh')
          accessToken = res.data.token
          config.headers['Authorization'] = `Bearer ${accessToken}`
          return api(config)
        } catch {
          accessToken = null
          window.location.href = '/login'
        }
      }
    }
    return Promise.reject(error)
  }
)

export default api
