import { Link, NavLink, useNavigate } from 'react-router-dom'
import { Button } from '../ui'
import { useAuth } from '../../context/useAuth'

export function Navbar() {
  const { isAuthenticated, user, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = async () => {
    await logout()
    navigate('/login', { replace: true })
  }

  return (
    <nav className="bg-white/80 backdrop-blur-md border-b border-dream-border/50 px-6 py-4 flex items-center justify-between sticky top-0 z-50">
      <Link
        to="/"
        className="font-bold text-xl bg-gradient-to-r from-dream-glow to-dream-accent bg-clip-text text-transparent hover:opacity-80 transition-opacity"
        style={{ fontFamily: "'Quicksand', sans-serif" }}
      >
        ✦ DreamLog
      </Link>

      <div className="flex items-center gap-5">
        <NavLink
          to="/explore"
          className={({ isActive }) =>
            isActive
              ? 'text-dream-glow font-semibold underline underline-offset-4 decoration-dream-primary'
              : 'text-dream-muted hover:text-dream-glow transition-colors font-medium'
          }
        >
          探索
        </NavLink>

        {isAuthenticated ? (
          <>
            <NavLink
              to="/dreams"
              className={({ isActive }) =>
                isActive
                  ? 'text-dream-glow font-semibold underline underline-offset-4 decoration-dream-primary'
                  : 'text-dream-muted hover:text-dream-glow transition-colors font-medium'
              }
            >
              我的夢境
            </NavLink>
            <Link to="/dreams/new">
              <Button variant="primary">記錄夢境</Button>
            </Link>
            <span className="text-dream-muted text-sm hidden sm:block">{user?.email}</span>
            <Button variant="secondary" onClick={() => { void handleLogout() }}>
              登出
            </Button>
          </>
        ) : (
          <Link to="/login">
            <Button variant="secondary">登入</Button>
          </Link>
        )}
      </div>
    </nav>
  )
}
