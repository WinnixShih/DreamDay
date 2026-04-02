import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import { AuthProvider } from './context/AuthContext'
import { PrivateRoute } from './components/auth/PrivateRoute'
import { RootLayout } from './components/layout/RootLayout'
import { DreamListPage } from './pages/DreamListPage'
import { CreateDreamPage } from './pages/CreateDreamPage'
import { DreamDetailPage } from './pages/DreamDetailPage'
import { EditDreamPage } from './pages/EditDreamPage'
import { ExplorePage } from './pages/ExplorePage'
import { LoginPage } from './pages/LoginPage'
import { RegisterPage } from './pages/RegisterPage'
import { PatternAnalysisPage } from './pages/PatternAnalysisPage'

const router = createBrowserRouter([
  {
    path: '/login',
    element: <LoginPage />,
  },
  {
    path: '/register',
    element: <RegisterPage />,
  },
  {
    path: '/',
    element: <RootLayout />,
    children: [
      {
        index: true,
        element: (
          <PrivateRoute>
            <DreamListPage />
          </PrivateRoute>
        ),
      },
      {
        path: 'dreams',
        element: (
          <PrivateRoute>
            <DreamListPage />
          </PrivateRoute>
        ),
      },
      {
        path: 'dreams/new',
        element: (
          <PrivateRoute>
            <CreateDreamPage />
          </PrivateRoute>
        ),
      },
      { path: 'dreams/:id', element: <DreamDetailPage /> },
      {
        path: 'dreams/:id/edit',
        element: (
          <PrivateRoute>
            <EditDreamPage />
          </PrivateRoute>
        ),
      },
      {
        path: 'my-dreams/patterns',
        element: (
          <PrivateRoute>
            <PatternAnalysisPage />
          </PrivateRoute>
        ),
      },
      { path: 'explore', element: <ExplorePage /> },
    ],
  },
])

export default function App() {
  return (
    <AuthProvider>
      <RouterProvider router={router} />
    </AuthProvider>
  )
}
