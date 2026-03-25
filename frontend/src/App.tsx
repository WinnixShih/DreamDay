import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import { RootLayout } from './components/layout/RootLayout'
import { DreamListPage } from './pages/DreamListPage'
import { CreateDreamPage } from './pages/CreateDreamPage'
import { DreamDetailPage } from './pages/DreamDetailPage'
import { EditDreamPage } from './pages/EditDreamPage'
import { ExplorePage } from './pages/ExplorePage'

const router = createBrowserRouter([
  {
    path: '/',
    element: <RootLayout />,
    children: [
      { index: true, element: <DreamListPage /> },
      { path: 'dreams/new', element: <CreateDreamPage /> },
      { path: 'dreams/:id', element: <DreamDetailPage /> },
      { path: 'dreams/:id/edit', element: <EditDreamPage /> },
      { path: 'explore', element: <ExplorePage /> },
    ],
  },
])

export default function App() {
  return <RouterProvider router={router} />
}
