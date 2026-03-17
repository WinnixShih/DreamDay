import { Outlet } from 'react-router-dom'
import { Navbar } from './Navbar'

export function RootLayout() {
  return (
    <div className="min-h-screen bg-dream-bg">
      <Navbar />
      <main className="max-w-4xl mx-auto px-6 py-8">
        <Outlet />
      </main>
    </div>
  )
}
