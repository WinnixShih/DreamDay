import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import axios from 'axios'
import { useAuth } from '../context/AuthContext'
import { registerSchema } from '../types/auth'
import { Input } from '../components/ui/Input'
import { Button } from '../components/ui/Button'

export function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [errors, setErrors] = useState<{ email?: string; password?: string; confirmPassword?: string }>({})
  const [serverError, setServerError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setServerError('')

    const result = registerSchema.safeParse({ email, password, confirmPassword })
    if (!result.success) {
      const fieldErrors: { email?: string; password?: string; confirmPassword?: string } = {}
      for (const issue of result.error.issues) {
        const field = issue.path[0] as 'email' | 'password' | 'confirmPassword'
        fieldErrors[field] = issue.message
      }
      setErrors(fieldErrors)
      return
    }
    setErrors({})

    setIsLoading(true)
    try {
      await register(email, password)
      navigate('/', { replace: true })
    } catch (err) {
      if (axios.isAxiosError(err)) {
        const msg = (err.response?.data as { message?: string })?.message
        setServerError(msg ?? '註冊失敗，請稍後再試')
      } else {
        setServerError('註冊失敗，請稍後再試')
      }
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-dream-bg flex items-center justify-center px-4">
      <div className="w-full max-w-md bg-dream-surface border border-dream-border rounded-xl p-8 flex flex-col gap-6">
        <div className="text-center">
          <h1 className="text-2xl font-bold text-white mb-1">建立帳號</h1>
          <p className="text-gray-400 text-sm">開始記錄您的夢境旅程</p>
        </div>

        {serverError && (
          <div className="bg-red-900/30 border border-red-500/50 rounded-lg px-4 py-3 text-red-400 text-sm">
            {serverError}
          </div>
        )}

        <form onSubmit={(e) => { void handleSubmit(e) }} className="flex flex-col gap-4">
          <Input
            label="Email"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            error={errors.email}
            placeholder="you@example.com"
            autoComplete="email"
          />
          <Input
            label="密碼"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            error={errors.password}
            placeholder="至少 8 個字元"
            autoComplete="new-password"
          />
          <Input
            label="確認密碼"
            type="password"
            value={confirmPassword}
            onChange={(e) => setConfirmPassword(e.target.value)}
            error={errors.confirmPassword}
            placeholder="再次輸入密碼"
            autoComplete="new-password"
          />
          <Button type="submit" variant="primary" isLoading={isLoading} className="w-full justify-center mt-2">
            註冊
          </Button>
        </form>

        <p className="text-center text-sm text-gray-400">
          已有帳號？{' '}
          <Link to="/login" className="text-dream-glow hover:text-white transition-colors">
            立即登入
          </Link>
        </p>
      </div>
    </div>
  )
}
