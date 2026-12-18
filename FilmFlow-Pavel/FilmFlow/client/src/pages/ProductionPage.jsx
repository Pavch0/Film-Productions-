import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api.js'
import MembersPanel from '../components/MembersPanel.jsx'
import ScenesPanel from '../components/ScenesPanel.jsx'
import TasksPanel from '../components/TasksPanel.jsx'
import { formatDate, formatMoney, statusLabels } from '../labels.js'

export default function ProductionPage() {
  const { id } = useParams()
  const [production, setProduction] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    api
      .get(`/api/productions/${id}`)
      .then(setProduction)
      .catch((err) => setError(err.messages[0]))
  }, [id])

  if (error)
    return (
      <div className="card">
        <p className="errors">{error}</p>
        <Link to="/">Към всички продукции</Link>
      </div>
    )
  if (!production) return <p className="muted">Зареждане…</p>

  return (
    <>
      <Link to="/" className="back">← Всички продукции</Link>
      <header className="slate">
        <div className="slate-stripe" aria-hidden="true" />
        <div className="slate-body">
          <h1>{production.title}</h1>
          <span className="chip">{statusLabels[production.status]}</span>
          {production.description && <p>{production.description}</p>}
          <dl className="facts">
            <div><dt>Продуцент</dt><dd>{production.producerName}</dd></div>
            <div><dt>Период</dt><dd>{formatDate(production.startDate)} – {formatDate(production.endDate)}</dd></div>
            <div><dt>Бюджет</dt><dd>{formatMoney(production.budget)}</dd></div>
          </dl>
        </div>
      </header>

      <MembersPanel productionId={production.id} canManage={production.canManage} />
      <ScenesPanel productionId={production.id} canManage={production.canManage} />
      <TasksPanel productionId={production.id} canManage={production.canManage} />
    </>
  )
}
