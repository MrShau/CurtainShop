import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { createBrowserRouter, RouterProvider } from 'react-router';
import Home from './pages/Home.tsx';
import CustomerLayout from './layouts/CustomerLayout.tsx';

const router = createBrowserRouter([
  {
    path: '/',
    Component: CustomerLayout,
    children: [
      {index: true, Component: Home}
    ]
  }
]);

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <RouterProvider router={router} />
  </StrictMode>,
)
