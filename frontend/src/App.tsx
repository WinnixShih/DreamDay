import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import { RootLayout } from './components/layout/RootLayout'
import { DreamListPage } from './pages/DreamListPage'

const router = createBrowserRouter([
  {
    path: '/',
    element: <RootLayout />,
    children: [
      { index: true, element: <DreamListPage /> },
      // More routes added in later steps
    ],
  },
])

export default function App() {
  return <RouterProvider router={router} />
}
