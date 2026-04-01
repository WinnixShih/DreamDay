import { Link, NavLink, useNavigate } from 'react-router-dom'
import { Button } from '../ui'
import { useAuth } from '../../context/AuthContext'

export function Navbar() {
  const { isAuthenticated, user, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = async () => {
    await logout()
    navigate('/login', { replace: true })
  }

  return (
    <nav className="bg-dream-surface border-b border-dream-border px-6 py-4 flex items-center justify-between">
      <Link to="/" className="text-dream-glow text-xl font-bold hover:text-white transition-colors">
        DreamLog
      </Link>
      <div className="flex items-center gap-6">
        <NavLink
          to="/explore"
          className={({ isActive }) =>
            isActive ? 'text-white font-medium' : 'text-gray-400 hover:text-white transition-colors'
          }
        >
          探索
        </NavLink>
        {isAuthenticated ? (
          <>
            <Link to="/dreams/new">
              <Button variant="primary">記錄夢境</Button>
            </Link>
            <span className="text-gray-400 text-sm">{user?.email}</span>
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
