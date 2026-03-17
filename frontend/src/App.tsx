import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import { RootLayout } from './components/layout/RootLayout'
import { DreamListPage } from './pages/DreamListPage'
import { CreateDreamPage } from './pages/CreateDreamPage'

const router = createBrowserRouter([
  {
    path: '/',
    element: <RootLayout />,
    children: [
      { index: true, element: <DreamListPage /> },
      { path: 'dreams/new', element: <CreateDreamPage /> },
    ],
  },
])

export default function App() {
  return <RouterProvider router={router} />
}
