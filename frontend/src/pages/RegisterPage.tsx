import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import axios from 'axios'
import { useTranslation } from 'react-i18next'
import { useAuth } from '../context/useAuth'
import { registerSchema } from '../types/auth'
import { Input } from '../components/ui/Input'
import { Button } from '../components/ui/Button'

export function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const { t } = useTranslation()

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
    <div className="min-h-screen bg-gradient-to-br from-dream-bg via-dream-primary/30 to-dream-secondary/20 flex items-center justify-center px-4 relative overflow-hidden">
      {/* Decoration orbs */}
      <div className="absolute top-10 right-10 w-72 h-72 bg-gradient-to-br from-dream-accent/30 to-transparent rounded-full blur-3xl pointer-events-none" />
      <div className="absolute bottom-10 left-10 w-72 h-72 bg-gradient-to-br from-dream-primary/40 to-transparent rounded-full blur-3xl pointer-events-none" />

      <div className="w-full max-w-md relative z-10">
        <div className="bg-white/80 backdrop-blur-xl border-2 border-dream-border/50 rounded-3xl p-8 flex flex-col gap-6 shadow-2xl shadow-dream-primary/20">
          <div className="text-center">
            <div className="inline-flex items-center justify-center w-14 h-14 rounded-full bg-gradient-to-br from-dream-accent to-dream-secondary mb-4 text-2xl shadow-lg shadow-dream-accent/30">
              ✧
            </div>
            <h1
              className="text-3xl font-bold bg-gradient-to-r from-dream-glow to-dream-accent bg-clip-text text-transparent mb-1"
              style={{ fontFamily: "'Quicksand', sans-serif" }}
            >
              {t('register.title')}
            </h1>
            <p className="text-dream-muted text-sm">{t('register.subtitle')}</p>
          </div>

          {serverError && (
            <div className="bg-red-50 border-l-4 border-red-400 rounded-lg px-4 py-3 text-red-600 text-sm font-medium">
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
              label={t('form.password')}
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              error={errors.password}
              placeholder={t('form.passwordPlaceholder')}
              autoComplete="new-password"
            />
            <Input
              label={t('form.confirmPassword')}
              type="password"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              error={errors.confirmPassword}
              placeholder={t('form.confirmPasswordPlaceholder')}
              autoComplete="new-password"
            />
            <Button type="submit" variant="primary" isLoading={isLoading} className="w-full justify-center mt-2">
              {t('register.submit')}
            </Button>
          </form>

          <p className="text-center text-sm text-dream-muted">
            {t('register.hasAccount')}{' '}
            <Link to="/login" className="font-semibold text-dream-glow hover:text-dream-accent transition-colors">
              {t('register.login')}
            </Link>
          </p>
        </div>

        <p className="text-center text-dream-muted/80 text-xs mt-5">您的夢境，我們守護 ✦</p>
      </div>
    </div>
  )
}
