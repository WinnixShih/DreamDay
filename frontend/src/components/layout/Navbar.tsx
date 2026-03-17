import { Link } from 'react-router-dom'
import { Button } from '../ui'

export function Navbar() {
  return (
    <nav className="bg-dream-surface border-b border-dream-border px-6 py-4 flex items-center justify-between">
      <Link to="/" className="text-dream-glow text-xl font-bold hover:text-white transition-colors">
        DreamLog
      </Link>
      <Link to="/dreams/new">
        <Button variant="primary">記錄夢境</Button>
      </Link>
    </nav>
  )
}
