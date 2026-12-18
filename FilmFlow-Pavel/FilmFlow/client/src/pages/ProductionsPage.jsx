import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api.js'
import { useAuth } from '../AuthContext.jsx'
import ErrorList from '../components/ErrorList.jsx'
import Options from '../components/Options.jsx'
import { formatDate, formatMoney, statusLabels } from '../labels.js'

const empty = { title: '', description: '', status: 'Planning', startDate: '', endDate: '', budget: 0 }

export default function ProductionsPage() {
  const { isManager } = useAuth()
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(true)
  const [form, setForm] = useState(null)
  const [errors, setErrors] = useState([])

  const load = useCallback(async () => {
    setItems(await api.get('/api/productions'))
    setLoading(false)
  }, [])

  useEffect(() => {
    load().catch((err) => {
      setErrors(err.messages)
      setLoading(false)
    })
  }, [load])

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  async function save(e) {
    e.preventDefault()
    if (!form.title.trim()) return setErrors(['Заглавието е задължително.'])
    if (form.startDate && form.endDate && form.endDate < form.startDate)
      return setErrors(['Крайната дата не може да е преди началната.'])

    const body = {
      title: form.title.trim(),
      description: form.description.trim() || null,
      status: form.status,
      startDate: form.startDate || null,
      endDate: form.endDate || null,
      budget: Number(form.budget) || 0,
    }
    try {
      if (form.id) await api.put(`/api/productions/${form.id}`, body)
      else await api.post('/api/productions', body)
      setForm(null)
      setErrors([])
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  async function remove(item) {
    if (!window.confirm(`Да се изтрие ли „${item.title}“ заедно със сцените и задачите?`)) return
    try {
      await api.del(`/api/productions/${item.id}`)
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  function edit(item) {
    setErrors([])
    setForm({
      id: item.id,
      title: item.title,
      description: item.description ?? '',
      status: item.status,
      startDate: item.startDate ?? '',
      endDate: item.endDate ?? '',
      budget: item.budget,
    })
  }

  return (
    <>
      <div className="page-head">
        <h1>Продукции</h1>
        {isManager && !form && (
          <button className="btn primary" onClick={() => { setErrors([]); setForm({ ...empty }) }}>
            Нова продукция
          </button>
        )}
      </div>

      {form && (
        <form className="card form" onSubmit={save} noValidate>
          <h2>{form.id ? 'Редакция на продукция' : 'Нова продукция'}</h2>
          <ErrorList errors={errors} />
          <label>
            Заглавие
            <input value={form.title} onChange={set('title')} />
          </label>
          <label>
            Описание
            <textarea rows="3" value={form.description} onChange={set('description')} />
          </label>
          <div className="row">
            <label>
              Статус
              <select value={form.status} onChange={set('status')}>
                <Options labels={statusLabels} />
              </select>
            </label>
            <label>
              Начало
              <input type="date" value={form.startDate} onChange={set('startDate')} />
            </label>
            <label>
              Край
              <input type="date" value={form.endDate} onChange={set('endDate')} />
            </label>
            <label>
              Бюджет (EUR)
              <input type="number" min="0" step="0.01" value={form.budget} onChange={set('budget')} />
            </label>
          </div>
          <div className="actions">
            <button className="btn primary">Запази</button>
            <button type="button" className="btn ghost" onClick={() => { setForm(null); setErrors([]) }}>
              Отказ
            </button>
          </div>
        </form>
      )}

      {!form && <ErrorList errors={errors} />}
      {loading && <p className="muted">Зареждане…</p>}
      {!loading && items.length === 0 && (
        <div className="card empty">
          {isManager
            ? 'Още нямате продукции. Създайте първата с бутона „Нова продукция“.'
            : 'Още не участвате в продукция. Продуцент може да ви добави по имейл.'}
        </div>
      )}

      <div className="list">
        {items.map((item) => (
          <article key={item.id} className={`card production status-${item.status}`}>
            <div className="production-main">
              <Link to={`/productions/${item.id}`} className="production-title">
                {item.title}
              </Link>
              <span className="chip">{statusLabels[item.status]}</span>
              <p className="muted">
                {formatDate(item.startDate)} – {formatDate(item.endDate)} · Продуцент: {item.producerName}
              </p>
              <p className="muted">
                {item.scenesCount} сцени, {item.tasksCount} задачи, бюджет {formatMoney(item.budget)}
              </p>
            </div>
            {item.canManage && (
              <div className="actions">
                <button className="btn ghost" onClick={() => edit(item)}>Редактирай</button>
                <button className="btn danger" onClick={() => remove(item)}>Изтрий</button>
              </div>
            )}
          </article>
        ))}
      </div>
    </>
  )
}
