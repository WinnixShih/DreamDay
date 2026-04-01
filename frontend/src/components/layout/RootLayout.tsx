import { Outlet } from 'react-router-dom'
import { Navbar } from './Navbar'

export function RootLayout() {
  return (
    <div className="min-h-screen bg-gradient-to-b from-dream-bg via-white/60 to-dream-bg">
      <Navbar />
      <main className="max-w-5xl mx-auto px-6 py-8">
        <Outlet />
      </main>
    </div>
  )
}
