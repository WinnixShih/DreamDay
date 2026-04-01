import { render, screen, act, waitFor } from '@testing-library/react'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import { AuthProvider } from './AuthContext'
import { useAuth } from './useAuth'

// Mock authApi before imports resolve
vi.mock('../api/auth', () => ({
  authApi: {
    refresh: vi.fn(),
    me: vi.fn(),
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
  },
}))

// Mock setAccessToken from client
vi.mock('../api/client', () => ({
  setAccessToken: vi.fn(),
}))

import { authApi } from '../api/auth'

// Helper to consume AuthContext in tests
function AuthConsumer() {
  const { user, token, isAuthenticated, isLoading } = useAuth()
  return (
    <div>
      <span data-testid="isLoading">{String(isLoading)}</span>
      <span data-testid="isAuthenticated">{String(isAuthenticated)}</span>
      <span data-testid="token">{token ?? 'null'}</span>
      <span data-testid="email">{user?.email ?? 'null'}</span>
    </div>
  )
}

function LoginConsumer() {
  const { login, isAuthenticated, isLoading, user } = useAuth()
  return (
    <div>
      <span data-testid="isLoading">{String(isLoading)}</span>
      <span data-testid="isAuthenticated">{String(isAuthenticated)}</span>
      <span data-testid="email">{user?.email ?? 'null'}</span>
      <button onClick={() => void login('test@example.com', 'password123')}>
        Login
      </button>
    </div>
  )
}

function LogoutConsumer() {
  const { logout, isAuthenticated } = useAuth()
  return (
    <div>
      <span data-testid="isAuthenticated">{String(isAuthenticated)}</span>
      <button onClick={() => void logout()}>Logout</button>
    </div>
  )
}

describe('AuthContext', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('starts with isLoading true and sets isLoading false after silent refresh completes', async () => {
    vi.mocked(authApi.refresh).mockRejectedValueOnce(new Error('no cookie'))

    render(
      <AuthProvider>
        <AuthConsumer />
      </AuthProvider>
    )

    // Initially loading
    expect(screen.getByTestId('isLoading').textContent).toBe('true')

    // After refresh fails, loading resolves to false
    await waitFor(() => {
      expect(screen.getByTestId('isLoading').textContent).toBe('false')
    })
    expect(screen.getByTestId('isAuthenticated').textContent).toBe('false')
  })

  it('login() success sets isAuthenticated to true and populates user', async () => {
    vi.mocked(authApi.refresh).mockRejectedValueOnce(new Error('no cookie'))
    vi.mocked(authApi.login).mockResolvedValueOnce({
      data: {
        token: 'access-token-123',
        user: { id: 'usr1', email: 'test@example.com' },
      },
    } as never)

    render(
      <AuthProvider>
        <LoginConsumer />
      </AuthProvider>
    )

    // Wait for silent refresh to complete
    await waitFor(() => {
      expect(screen.getByTestId('isLoading').textContent).toBe('false')
    })

    await act(async () => {
      screen.getByRole('button', { name: 'Login' }).click()
    })

    await waitFor(() => {
      expect(screen.getByTestId('isAuthenticated').textContent).toBe('true')
      expect(screen.getByTestId('email').textContent).toBe('test@example.com')
    })
  })

  it('logout() clears isAuthenticated and user', async () => {
    // Simulate already logged in via silent refresh
    vi.mocked(authApi.refresh).mockResolvedValueOnce({
      data: { token: 'access-token-abc' },
    } as never)
    vi.mocked(authApi.me).mockResolvedValueOnce({
      data: { id: 'usr1', email: 'logged@example.com' },
    } as never)
    vi.mocked(authApi.logout).mockResolvedValueOnce({ data: {} } as never)

    render(
      <AuthProvider>
        <LogoutConsumer />
      </AuthProvider>
    )

    // Wait until authenticated
    await waitFor(() => {
      expect(screen.getByTestId('isAuthenticated').textContent).toBe('true')
    })

    await act(async () => {
      screen.getByRole('button', { name: 'Logout' }).click()
    })

    await waitFor(() => {
      expect(screen.getByTestId('isAuthenticated').textContent).toBe('false')
    })
  })

  it('silent refresh success sets token and user', async () => {
    vi.mocked(authApi.refresh).mockResolvedValueOnce({
      data: { token: 'refreshed-token' },
    } as never)
    vi.mocked(authApi.me).mockResolvedValueOnce({
      data: { id: 'usr2', email: 'silent@example.com' },
    } as never)

    render(
      <AuthProvider>
        <AuthConsumer />
      </AuthProvider>
    )

    await waitFor(() => {
      expect(screen.getByTestId('isLoading').textContent).toBe('false')
      expect(screen.getByTestId('isAuthenticated').textContent).toBe('true')
      expect(screen.getByTestId('token').textContent).toBe('refreshed-token')
      expect(screen.getByTestId('email').textContent).toBe('silent@example.com')
    })
  })

  it('silent refresh failure keeps guest state', async () => {
    vi.mocked(authApi.refresh).mockRejectedValueOnce(new Error('expired'))

    render(
      <AuthProvider>
        <AuthConsumer />
      </AuthProvider>
    )

    await waitFor(() => {
      expect(screen.getByTestId('isLoading').textContent).toBe('false')
    })

    expect(screen.getByTestId('isAuthenticated').textContent).toBe('false')
    expect(screen.getByTestId('token').textContent).toBe('null')
    expect(screen.getByTestId('email').textContent).toBe('null')
  })
})
