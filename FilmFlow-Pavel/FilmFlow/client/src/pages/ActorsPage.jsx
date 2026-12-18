import { useCallback, useEffect, useState } from 'react'
import { api } from '../api.js'
import { useAuth } from '../AuthContext.jsx'
import ErrorList from '../components/ErrorList.jsx'

const empty = { fullName: '', email: '', phone: '' }

export default function ActorsPage() {
  const { isManager } = useAuth()
  const [items, setItems] = useState([])
  const [form, setForm] = useState(null)
  const [errors, setErrors] = useState([])

  const load = useCallback(async () => setItems(await api.get('/api/actors')), [])

  useEffect(() => {
    load().catch((err) => setErrors(err.messages))
  }, [load])

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  async function save(e) {
    e.preventDefault()
    const problems = []
    if (!form.fullName.trim()) problems.push('Името на актьора е задължително.')
    if (form.email.trim() && !/^\S+@\S+\.\S+$/.test(form.email.trim())) problems.push('Въведете валиден имейл.')
    if (problems.length > 0) return setErrors(problems)

    const body = { fullName: form.fullName.trim(), email: form.email.trim() || null, phone: form.phone.trim() || null }
    try {
      if (form.id) await api.put(`/api/actors/${form.id}`, body)
      else await api.post('/api/actors', body)
      setForm(null)
      setErrors([])
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  async function remove(item) {
    if (!window.confirm(`Да се изтрие ли ${item.fullName}?`)) return
    try {
      await api.del(`/api/actors/${item.id}`)
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  return (
    <>
      <div className="page-head">
        <h1>Актьори</h1>
        {isManager && !form && (
          <button className="btn primary" onClick={() => { setErrors([]); setForm({ ...empty }) }}>Нов актьор</button>
        )}
      </div>

      {form && (
        <form className="card form" onSubmit={save} noValidate>
          <ErrorList errors={errors} />
          <div className="row">
            <label className="grow">
              Име
              <input value={form.fullName} onChange={set('fullName')} />
            </label>
            <label>
              Имейл
              <input value={form.email} onChange={set('email')} />
            </label>
            <label>
              Телефон
              <input value={form.phone} onChange={set('phone')} />
            </label>
          </div>
          <div className="actions">
            <button className="btn primary">Запази</button>
            <button type="button" className="btn ghost" onClick={() => { setForm(null); setErrors([]) }}>Отказ</button>
          </div>
        </form>
      )}

      {!form && <ErrorList errors={errors} />}
      <div className="card panel">
        {items.length === 0 ? (
          <p className="muted">Още няма добавени актьори.</p>
        ) : (
          <table>
            <thead>
              <tr><th>Име</th><th>Имейл</th><th>Телефон</th><th /></tr>
            </thead>
            <tbody>
              {items.map((a) => (
                <tr key={a.id}>
                  <td>{a.fullName}</td>
                  <td>{a.email ?? '—'}</td>
                  <td>{a.phone ?? '—'}</td>
                  <td className="right">
                    {isManager && (
                      <>
                        <button className="btn ghost small" onClick={() => { setErrors([]); setForm({ id: a.id, fullName: a.fullName, email: a.email ?? '', phone: a.phone ?? '' }) }}>Редактирай</button>{' '}
                        <button className="btn danger small" onClick={() => remove(a)}>Изтрий</button>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </>
  )
}
