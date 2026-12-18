import { useCallback, useEffect, useState } from 'react'
import { api } from '../api.js'
import ErrorList from './ErrorList.jsx'
import Options from './Options.jsx'
import { settingLabels, timeLabels } from '../labels.js'

const empty = {
  number: 1, title: '', description: '', setting: 'Interior', timeOfDay: 'Day',
  estimatedMinutes: 60, locationId: '', actorIds: [],
}

export default function ScenesPanel({ productionId, canManage }) {
  const [scenes, setScenes] = useState([])
  const [actors, setActors] = useState([])
  const [locations, setLocations] = useState([])
  const [form, setForm] = useState(null)
  const [errors, setErrors] = useState([])
  const base = `/api/productions/${productionId}/scenes`

  const load = useCallback(async () => setScenes(await api.get(base)), [base])

  useEffect(() => {
    load().catch((err) => setErrors(err.messages))
    if (canManage) {
      api.get('/api/actors').then(setActors).catch(() => {})
      api.get('/api/locations').then(setLocations).catch(() => {})
    }
  }, [load, canManage])

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value })

  function toggleActor(id) {
    const has = form.actorIds.includes(id)
    setForm({ ...form, actorIds: has ? form.actorIds.filter((a) => a !== id) : [...form.actorIds, id] })
  }

  function openNew() {
    const next = scenes.length ? Math.max(...scenes.map((s) => s.number)) + 1 : 1
    setErrors([])
    setForm({ ...empty, number: next })
  }

  function edit(scene) {
    setErrors([])
    setForm({
      id: scene.id, number: scene.number, title: scene.title, description: scene.description ?? '',
      setting: scene.setting, timeOfDay: scene.timeOfDay, estimatedMinutes: scene.estimatedMinutes,
      locationId: scene.locationId ?? '', actorIds: scene.actorIds,
    })
  }

  async function save(e) {
    e.preventDefault()
    const problems = []
    if (!form.title.trim()) problems.push('Заглавието на сцената е задължително.')
    if (!(Number(form.number) >= 1)) problems.push('Номерът на сцената трябва да е поне 1.')
    if (Number(form.estimatedMinutes) < 0) problems.push('Продължителността не може да е отрицателна.')
    if (problems.length > 0) return setErrors(problems)

    const body = {
      number: Number(form.number),
      title: form.title.trim(),
      description: form.description.trim() || null,
      setting: form.setting,
      timeOfDay: form.timeOfDay,
      estimatedMinutes: Number(form.estimatedMinutes) || 0,
      locationId: form.locationId ? Number(form.locationId) : null,
      actorIds: form.actorIds,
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

  async function remove(scene) {
    if (!window.confirm(`Да се изтрие ли сцена ${scene.number}?`)) return
    try {
      await api.del(`${base}/${scene.id}`)
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  return (
    <section className="card panel">
      <div className="panel-head">
        <h2>Сцени</h2>
        {canManage && !form && <button className="btn primary" onClick={openNew}>Нова сцена</button>}
      </div>

      {form && (
        <form className="form" onSubmit={save} noValidate>
          <div className="row">
            <label className="narrow">
              №
              <input type="number" min="1" value={form.number} onChange={set('number')} />
            </label>
            <label className="grow">
              Заглавие
              <input value={form.title} onChange={set('title')} />
            </label>
          </div>
          <label>
            Описание
            <textarea rows="2" value={form.description} onChange={set('description')} />
          </label>
          <div className="row">
            <label>
              Среда
              <select value={form.setting} onChange={set('setting')}><Options labels={settingLabels} /></select>
            </label>
            <label>
              Време
              <select value={form.timeOfDay} onChange={set('timeOfDay')}><Options labels={timeLabels} /></select>
            </label>
            <label>
              Минути
              <input type="number" min="0" value={form.estimatedMinutes} onChange={set('estimatedMinutes')} />
            </label>
            <label>
              Локация
              <select value={form.locationId} onChange={set('locationId')}>
                <option value="">— без —</option>
                {locations.map((l) => <option key={l.id} value={l.id}>{l.name}</option>)}
              </select>
            </label>
          </div>
          <fieldset>
            <legend>Актьори</legend>
            {actors.length === 0 && <span className="muted">Няма добавени актьори.</span>}
            {actors.map((a) => (
              <label key={a.id} className="check">
                <input type="checkbox" checked={form.actorIds.includes(a.id)} onChange={() => toggleActor(a.id)} />
                {a.fullName}
              </label>
            ))}
          </fieldset>
          <ErrorList errors={errors} />
          <div className="actions">
            <button className="btn primary">Запази</button>
            <button type="button" className="btn ghost" onClick={() => { setForm(null); setErrors([]) }}>Отказ</button>
          </div>
        </form>
      )}

      {!form && <ErrorList errors={errors} />}
      {scenes.length === 0 ? (
        <p className="muted">Все още няма сцени.</p>
      ) : (
        <table>
          <thead>
            <tr><th>№</th><th>Сцена</th><th>Среда</th><th>Локация</th><th>Актьори</th><th>Мин.</th><th /></tr>
          </thead>
          <tbody>
            {scenes.map((s) => (
              <tr key={s.id}>
                <td>{s.number}</td>
                <td>{s.title}</td>
                <td>{settingLabels[s.setting]}, {timeLabels[s.timeOfDay].toLowerCase()}</td>
                <td>{s.locationName ?? '—'}</td>
                <td>{s.actors.join(', ') || '—'}</td>
                <td>{s.estimatedMinutes}</td>
                <td className="right">
                  {canManage && (
                    <>
                      <button className="btn ghost small" onClick={() => edit(s)}>Редактирай</button>{' '}
                      <button className="btn danger small" onClick={() => remove(s)}>Изтрий</button>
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
