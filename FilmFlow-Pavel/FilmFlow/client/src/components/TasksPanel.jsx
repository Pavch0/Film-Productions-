import { useCallback, useEffect, useState } from 'react'
import { api } from '../api.js'
import { useAuth } from '../AuthContext.jsx'
import ErrorList from './ErrorList.jsx'
import Options from './Options.jsx'
import { formatDate, priorityLabels, taskStatusLabels } from '../labels.js'

const empty = { title: '', description: '', dueDate: '', priority: 'Medium', status: 'ToDo', assignedToId: '', sceneId: '' }

export default function TasksPanel({ productionId, canManage }) {
  const { user } = useAuth()
  const [tasks, setTasks] = useState([])
  const [members, setMembers] = useState([])
  const [scenes, setScenes] = useState([])
  const [form, setForm] = useState(null)
  const [errors, setErrors] = useState([])
  const base = `/api/productions/${productionId}/tasks`

  const load = useCallback(async () => setTasks(await api.get(base)), [base])

  useEffect(() => {
    load().catch((err) => setErrors(err.messages))
    if (canManage) {
      api.get(`/api/productions/${productionId}/members`).then(setMembers).catch(() => {})
      api.get(`/api/productions/${productionId}/scenes`).then(setScenes).catch(() => {})
    }
  }, [load, canManage, productionId])

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  function edit(task) {
    setErrors([])
    setForm({
      id: task.id, title: task.title, description: task.description ?? '', dueDate: task.dueDate ?? '',
      priority: task.priority, status: task.status, assignedToId: task.assignedToId ?? '', sceneId: task.sceneId ?? '',
    })
  }

  async function save(e) {
    e.preventDefault()
    if (!form.title.trim()) return setErrors(['Заглавието на задачата е задължително.'])

    const body = {
      title: form.title.trim(),
      description: form.description.trim() || null,
      dueDate: form.dueDate || null,
      priority: form.priority,
      status: form.status,
      assignedToId: form.assignedToId || null,
      sceneId: form.sceneId ? Number(form.sceneId) : null,
    }
    try {
      if (form.id) await api.put(`${base}/${form.id}`, body)
      else await api.post(base, body)
      setForm(null)
      setErrors([])
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  async function changeStatus(task, status) {
    try {
      await api.put(`${base}/${task.id}/status`, { status })
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  async function remove(task) {
    if (!window.confirm(`Да се изтрие ли задача „${task.title}“?`)) return
    try {
      await api.del(`${base}/${task.id}`)
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  return (
    <section className="card panel">
      <div className="panel-head">
        <h2>Задачи</h2>
        {canManage && !form && (
          <button className="btn primary" onClick={() => { setErrors([]); setForm({ ...empty }) }}>Нова задача</button>
        )}
      </div>

      {form && (
        <form className="form" onSubmit={save} noValidate>
          <label>
            Заглавие
            <input value={form.title} onChange={set('title')} />
          </label>
          <label>
            Описание
            <textarea rows="2" value={form.description} onChange={set('description')} />
          </label>
          <div className="row">
            <label>
              Срок
              <input type="date" value={form.dueDate} onChange={set('dueDate')} />
            </label>
            <label>
              Приоритет
              <select value={form.priority} onChange={set('priority')}><Options labels={priorityLabels} /></select>
            </label>
            <label>
              Статус
              <select value={form.status} onChange={set('status')}><Options labels={taskStatusLabels} /></select>
            </label>
          </div>
          <div className="row">
            <label>
              Възложена на
              <select value={form.assignedToId} onChange={set('assignedToId')}>
                <option value="">— никого —</option>
                {members.map((m) => <option key={m.userId} value={m.userId}>{m.name}</option>)}
              </select>
            </label>
            <label>
              Към сцена
              <select value={form.sceneId} onChange={set('sceneId')}>
                <option value="">— без —</option>
                {scenes.map((s) => <option key={s.id} value={s.id}>{s.number}. {s.title}</option>)}
              </select>
            </label>
          </div>
          <ErrorList errors={errors} />
          <div className="actions">
            <button className="btn primary">Запази</button>
            <button type="button" className="btn ghost" onClick={() => { setForm(null); setErrors([]) }}>Отказ</button>
          </div>
        </form>
      )}

      {!form && <ErrorList errors={errors} />}
      {tasks.length === 0 ? (
        <p className="muted">Все още няма задачи.</p>
      ) : (
        <table>
          <thead>
            <tr><th>Задача</th><th>Отговорник</th><th>Срок</th><th>Приоритет</th><th>Статус</th><th /></tr>
          </thead>
          <tbody>
            {tasks.map((t) => (
              <tr key={t.id}>
                <td>
                  {t.title}
                  {t.sceneTitle && <span className="muted"> · сцена „{t.sceneTitle}“</span>}
                </td>
                <td>{t.assignedToName ?? '—'}</td>
                <td>{formatDate(t.dueDate)}</td>
                <td><span className={`chip priority-${t.priority}`}>{priorityLabels[t.priority]}</span></td>
                <td>
                  {canManage || t.assignedToId === user.id ? (
                    <select value={t.status} onChange={(e) => changeStatus(t, e.target.value)}>
                      <Options labels={taskStatusLabels} />
                    </select>
                  ) : (
                    taskStatusLabels[t.status]
                  )}
                </td>
                <td className="right">
                  {canManage && (
                    <>
                      <button className="btn ghost small" onClick={() => edit(t)}>Редактирай</button>{' '}
                      <button className="btn danger small" onClick={() => remove(t)}>Изтрий</button>
                    </>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}
