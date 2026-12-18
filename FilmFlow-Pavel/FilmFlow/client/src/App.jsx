import { Link, NavLink, Navigate, Outlet, Route, Routes, useNavigate } from 'react-router-dom'
import { useAuth } from './AuthContext.jsx'
import { roleLabels } from './labels.js'
import LoginPage from './pages/LoginPage.jsx'
import RegisterPage from './pages/RegisterPage.jsx'
import ProductionsPage from './pages/ProductionsPage.jsx'
import ProductionPage from './pages/ProductionPage.jsx'
import ActorsPage from './pages/ActorsPage.jsx'
import LocationsPage from './pages/LocationsPage.jsx'

function Layout() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  async function handleLogout() {
    await logout()
    navigate('/login')
  }

  return (
    <>
      <header className="topbar">
        <Link to="/" className="brand">
          FilmFlow
        </Link>
        <nav>
          <NavLink to="/" end>
            Продукции
          </NavLink>
          <NavLink to="/actors">Актьори</NavLink>
          <NavLink to="/locations">Локации</NavLink>
        </nav>
        <div className="userbox">
          <span>
            {user.firstName} {user.lastName}
          </span>
          <span className="chip">{roleLabels[user.roles[0]] ?? 'Потребител'}</span>
          <button className="btn ghost" onClick={handleLogout}>
            Изход
          </button>
        </div>
      </header>
      <main className="container">
        <Outlet />
      </main>
    </>
  )
}

function Protected() {
  const { user, loading } = useAuth()
  if (loading) return <p className="muted center">Зареждане…</p>
  if (!user) return <Navigate to="/login" replace />
  return <Layout />
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route element={<Protected />}>
        <Route index element={<ProductionsPage />} />
        <Route path="productions/:id" element={<ProductionPage />} />
        <Route path="actors" element={<ActorsPage />} />
        <Route path="locations" element={<LocationsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
