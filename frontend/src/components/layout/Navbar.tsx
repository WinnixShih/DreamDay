import { Link, NavLink, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { Button } from '../ui'
import { useAuth } from '../../context/useAuth'

export function Navbar() {
  const { isAuthenticated, user, logout } = useAuth()
  const navigate = useNavigate()
  const { t } = useTranslation()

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
              ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text font-semibold px-4 py-2 rounded-xl transition-all duration-200'
              : 'text-dream-muted hover:text-dream-glow transition-colors font-medium px-4 py-2'
          }
        >
          {t('nav.explore')}
        </NavLink>

        {isAuthenticated ? (
          <>
            <NavLink
              to="/dreams"
              end
              className={({ isActive }) =>
                isActive
                  ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text font-semibold px-4 py-2 rounded-xl transition-all duration-200'
                  : 'text-dream-muted hover:text-dream-glow transition-colors font-medium px-4 py-2'
              }
            >
              {t('nav.myDreams')}
            </NavLink>
            <NavLink
              to="/dreams/new"
              className={({ isActive }) =>
                isActive
                  ? 'bg-gradient-to-r from-dream-primary to-dream-accent text-dream-text font-semibold px-4 py-2 rounded-xl transition-all duration-200'
                  : 'text-dream-muted hover:text-dream-glow transition-colors font-medium px-4 py-2'
              }
            >
              {t('nav.newDream')}
            </NavLink>
            <span className="text-dream-muted text-sm hidden sm:block">{user?.email}</span>
            <Button variant="secondary" onClick={() => { void handleLogout() }}>
              {t('nav.logout')}
            </Button>
          </>
        ) : (
          <Link to="/login">
            <Button variant="secondary">{t('nav.login')}</Button>
          </Link>
        )}
      </div>
    </nav>
  )
}
