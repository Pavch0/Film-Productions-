import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../AuthContext.jsx'
import ErrorList from '../components/ErrorList.jsx'

const passwordRule = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$/

export default function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [form, setForm] = useState({ firstName: '', lastName: '', email: '', password: '', role: 'CrewMember' })
  const [errors, setErrors] = useState([])
  const [busy, setBusy] = useState(false)

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  async function submit(e) {
    e.preventDefault()
    const problems = []
    if (!form.firstName.trim()) problems.push('Името е задължително.')
    if (!form.lastName.trim()) problems.push('Фамилията е задължителна.')
    if (!/^\S+@\S+\.\S+$/.test(form.email.trim())) problems.push('Въведете валиден имейл.')
    if (!passwordRule.test(form.password))
      problems.push('Паролата трябва да е поне 8 знака, с главна и малка буква, цифра и специален символ.')
    if (problems.length > 0) return setErrors(problems)

    setBusy(true)
    setErrors([])
    try {
      await register({ ...form, email: form.email.trim() })
      navigate('/')
    } catch (err) {
      setErrors(err.messages ?? ['Възникна грешка.'])
      setBusy(false)
    }
  }

  return (
    <div className="auth-wrap">
      <form className="auth-card" onSubmit={submit} noValidate>
        <h1 className="auth-title">Нов акаунт</h1>
        <ErrorList errors={errors} />
        <div className="row">
          <label>
            Име
            <input value={form.firstName} onChange={set('firstName')} />
          </label>
          <label>
            Фамилия
            <input value={form.lastName} onChange={set('lastName')} />
          </label>
        </div>
        <label>
          Имейл
          <input type="email" value={form.email} onChange={set('email')} autoComplete="username" />
        </label>
        <label>
          Парола
          <input type="password" value={form.password} onChange={set('password')} autoComplete="new-password" />
        </label>
        <label>
          Роля
          <select value={form.role} onChange={set('role')}>
            <option value="CrewMember">Член на екипа</option>
            <option value="Producer">Продуцент</option>
          </select>
        </label>
        <button className="btn primary" disabled={busy}>
          {busy ? 'Създаване…' : 'Създай акаунт'}
        </button>
        <p className="muted">
          Вече имате акаунт? <Link to="/login">Вход</Link>
        </p>
      </form>
    </div>
  )
}
