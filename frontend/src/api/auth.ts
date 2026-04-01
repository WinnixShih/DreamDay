import { api } from './client'

export interface UserInfo {
  id: string
  email: string
}

export interface AuthResponse {
  token: string
  user: UserInfo
}

export const authApi = {
  register: (email: string, password: string) =>
    api.post<AuthResponse>('/auth/register', { email, password }),

  login: (email: string, password: string) =>
    api.post<AuthResponse>('/auth/login', { email, password }),

  refresh: () =>
    api.post<{ token: string }>('/auth/refresh'),

  logout: () =>
    api.post('/auth/logout'),

  me: () =>
    api.get<UserInfo>('/auth/me'),
}
