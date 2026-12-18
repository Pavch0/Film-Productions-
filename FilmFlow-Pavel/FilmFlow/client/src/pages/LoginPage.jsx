import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../AuthContext.jsx'
import ErrorList from '../components/ErrorList.jsx'

export default function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errors, setErrors] = useState([])
  const [busy, setBusy] = useState(false)

  async function submit(e) {
    e.preventDefault()
    const problems = []
    if (!email.trim()) problems.push('Имейлът е задължителен.')
    else if (!/^\S+@\S+\.\S+$/.test(email.trim())) problems.push('Въведете валиден имейл.')
    if (!password) problems.push('Паролата е задължителна.')
    if (problems.length > 0) return setErrors(problems)

    setBusy(true)
    setErrors([])
    try {
      await login(email.trim(), password)
      navigate('/')
    } catch (err) {
      setErrors(err.messages ?? ['Възникна грешка.'])
      setBusy(false)
    }
  }

  return (
    <div className="auth-wrap">
      <form className="auth-card" onSubmit={submit} noValidate>
        <h1 className="auth-title">FilmFlow</h1>
        <p className="muted">Влезте, за да управлявате продукциите си.</p>
        <ErrorList errors={errors} />
        <label>
          Имейл
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} autoComplete="username" />
        </label>
        <label>
          Парола
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} autoComplete="current-password" />
        </label>
        <button className="btn primary" disabled={busy}>
          {busy ? 'Вход…' : 'Вход'}
        </button>
        <p className="muted">
          Нямате акаунт? <Link to="/register">Регистрирайте се</Link>
        </p>
      </form>
    </div>
  )
}
