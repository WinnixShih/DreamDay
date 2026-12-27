import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import { MemoryRouter } from 'react-router-dom'
import { LoginPage } from './LoginPage'

const mockLogin = vi.fn()
const mockNavigate = vi.fn()

vi.mock('../context/useAuth', () => ({
  useAuth: () => ({
    login: mockLogin,
    isAuthenticated: false,
    isLoading: false,
  }),
}))

vi.mock('react-router-dom', async (importOriginal) => {
  const actual = await importOriginal<typeof import('react-router-dom')>()
  return {
    ...actual,
    useNavigate: () => mockNavigate,
  }
})

function renderLoginPage() {
  return render(
    <MemoryRouter>
      <LoginPage />
    </MemoryRouter>
  )
}

describe('LoginPage', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders email input, password input, and submit button', () => {
    renderLoginPage()

    expect(screen.getByPlaceholderText('you@example.com')).toBeInTheDocument()
    expect(screen.getByPlaceholderText('至少 8 個字元')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: /登入/i })).toBeInTheDocument()
  })

  it('calls login() with email and password on form submit', async () => {
    mockLogin.mockResolvedValueOnce(undefined)
    renderLoginPage()

    fireEvent.change(screen.getByPlaceholderText('you@example.com'), {
      target: { value: 'user@example.com' },
    })
    fireEvent.change(screen.getByPlaceholderText('至少 8 個字元'), {
      target: { value: 'password123' },
    })
    fireEvent.click(screen.getByRole('button', { name: /登入/i }))

    await waitFor(() => {
      expect(mockLogin).toHaveBeenCalledWith('user@example.com', 'password123')
    })
  })

  it('navigates to / after successful login', async () => {
    mockLogin.mockResolvedValueOnce(undefined)
    renderLoginPage()

    fireEvent.change(screen.getByPlaceholderText('you@example.com'), {
      target: { value: 'user@example.com' },
    })
    fireEvent.change(screen.getByPlaceholderText('至少 8 個字元'), {
      target: { value: 'password123' },
    })
    fireEvent.click(screen.getByRole('button', { name: /登入/i }))

    await waitFor(() => {
      expect(mockNavigate).toHaveBeenCalledWith('/', { replace: true })
    })
  })

  it('displays error message when login throws an error', async () => {
    const { default: axios } = await import('axios')
    const axiosError = new axios.AxiosError('Unauthorized')
    axiosError.response = {
      data: { error_code: 'INVALID_CREDENTIALS' },
      status: 401,
      statusText: 'Unauthorized',
      headers: {},
      config: {} as never,
    }
    mockLogin.mockRejectedValueOnce(axiosError)
    renderLoginPage()

    fireEvent.change(screen.getByPlaceholderText('you@example.com'), {
      target: { value: 'bad@example.com' },
    })
    fireEvent.change(screen.getByPlaceholderText('至少 8 個字元'), {
      target: { value: 'wrongpassword' },
    })
    fireEvent.click(screen.getByRole('button', { name: /登入/i }))

    await waitFor(() => {
      expect(screen.getByText('Email 或密碼錯誤')).toBeInTheDocument()
    })
  })
})
