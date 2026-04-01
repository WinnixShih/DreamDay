import { createContext, useContext, useState, useEffect, useCallback, type ReactNode } from 'react'
import { authApi, type UserInfo } from '../api/auth'
import { setAccessToken } from '../api/client'

interface AuthContextType {
  user: UserInfo | null
  token: string | null
  isAuthenticated: boolean
  isLoading: boolean
  login: (email: string, password: string) => Promise<void>
  register: (email: string, password: string) => Promise<void>
  logout: () => Promise<void>
}

const AuthContext = createContext<AuthContextType | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<UserInfo | null>(null)
  const [token, setToken] = useState<string | null>(null)
  const [isLoading, setIsLoading] = useState(true)

  // On mount: attempt silent refresh via HttpOnly cookie
  useEffect(() => {
    const tryRefresh = async () => {
      try {
        const res = await authApi.refresh()
        setToken(res.data.token)
        setAccessToken(res.data.token)
        const meRes = await authApi.me()
        setUser(meRes.data)
      } catch {
        // Cookie absent or expired — remain as guest
      } finally {
        setIsLoading(false)
      }
    }
    void tryRefresh()
  }, [])

  const login = useCallback(async (email: string, password: string) => {
    const res = await authApi.login(email, password)
    setToken(res.data.token)
    setAccessToken(res.data.token)
    setUser(res.data.user)
  }, [])

  const register = useCallback(async (email: string, password: string) => {
    const res = await authApi.register(email, password)
    setToken(res.data.token)
    setAccessToken(res.data.token)
    setUser(res.data.user)
  }, [])

  const logout = useCallback(async () => {
    try {
      await authApi.logout()
    } finally {
      setToken(null)
      setAccessToken(null)
      setUser(null)
    }
  }, [])

  return (
    <AuthContext.Provider value={{
      user,
      token,
      isAuthenticated: !!token,
      isLoading,
      login,
      register,
      logout,
    }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
