import { useCallback, useEffect, useState } from 'react'
import { api } from '../api.js'
import { useAuth } from '../AuthContext.jsx'
import ErrorList from '../components/ErrorList.jsx'

const empty = { name: '', address: '', city: '', contactPhone: '', notes: '' }

export default function LocationsPage() {
  const { isManager } = useAuth()
  const [items, setItems] = useState([])
  const [form, setForm] = useState(null)
  const [errors, setErrors] = useState([])

  const load = useCallback(async () => setItems(await api.get('/api/locations')), [])

  useEffect(() => {
    load().catch((err) => setErrors(err.messages))
  }, [load])

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  async function save(e) {
    e.preventDefault()
    if (!form.name.trim()) return setErrors(['Името на локацията е задължително.'])

    const body = {
      name: form.name.trim(),
      address: form.address.trim() || null,
      city: form.city.trim() || null,
      contactPhone: form.contactPhone.trim() || null,
      notes: form.notes.trim() || null,
    }
    try {
      if (form.id) await api.put(`/api/locations/${form.id}`, body)
      else await api.post('/api/locations', body)
      setForm(null)
      setErrors([])
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  async function remove(item) {
    if (!window.confirm(`Да се изтрие ли „${item.name}“?`)) return
    try {
      await api.del(`/api/locations/${item.id}`)
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  function edit(l) {
    setErrors([])
    setForm({
      id: l.id, name: l.name, address: l.address ?? '', city: l.city ?? '',
      contactPhone: l.contactPhone ?? '', notes: l.notes ?? '',
    })
  }

  return (
    <>
      <div className="page-head">
        <h1>Локации</h1>
        {isManager && !form && (
          <button className="btn primary" onClick={() => { setErrors([]); setForm({ ...empty }) }}>Нова локация</button>
        )}
      </div>

      {form && (
        <form className="card form" onSubmit={save} noValidate>
          <ErrorList errors={errors} />
          <div className="row">
            <label className="grow">
              Име
              <input value={form.name} onChange={set('name')} />
            </label>
            <label>
              Град
              <input value={form.city} onChange={set('city')} />
            </label>
          </div>
          <div className="row">
            <label className="grow">
              Адрес
              <input value={form.address} onChange={set('address')} />
            </label>
            <label>
              Телефон
              <input value={form.contactPhone} onChange={set('contactPhone')} />
            </label>
          </div>
          <label>
            Бележки
            <textarea rows="2" value={form.notes} onChange={set('notes')} />
          </label>
          <div className="actions">
            <button className="btn primary">Запази</button>
            <button type="button" className="btn ghost" onClick={() => { setForm(null); setErrors([]) }}>Отказ</button>
          </div>
        </form>
      )}

      {!form && <ErrorList errors={errors} />}
      <div className="card panel">
        {items.length === 0 ? (
          <p className="muted">Още няма добавени локации.</p>
        ) : (
          <table>
            <thead>
              <tr><th>Име</th><th>Адрес</th><th>Телефон</th><th /></tr>
            </thead>
            <tbody>
              {items.map((l) => (
                <tr key={l.id}>
                  <td>{l.name}</td>
                  <td>{[l.address, l.city].filter(Boolean).join(', ') || '—'}</td>
                  <td>{l.contactPhone ?? '—'}</td>
                  <td className="right">
                    {isManager && (
                      <>
                        <button className="btn ghost small" onClick={() => edit(l)}>Редактирай</button>{' '}
                        <button className="btn danger small" onClick={() => remove(l)}>Изтрий</button>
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
