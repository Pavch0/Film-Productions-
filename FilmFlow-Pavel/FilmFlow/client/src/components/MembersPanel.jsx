import { useCallback, useEffect, useState } from 'react'
import { api } from '../api.js'
import ErrorList from './ErrorList.jsx'
import Options from './Options.jsx'
import { crewRoleLabels, memberRoleLabels } from '../labels.js'

export default function MembersPanel({ productionId, canManage }) {
  const [members, setMembers] = useState([])
  const [email, setEmail] = useState('')
  const [role, setRole] = useState('Other')
  const [errors, setErrors] = useState([])
  const base = `/api/productions/${productionId}/members`

  const load = useCallback(async () => setMembers(await api.get(base)), [base])

  useEffect(() => {
    load().catch((err) => setErrors(err.messages))
  }, [load])

  async function add(e) {
    e.preventDefault()
    if (!/^\S+@\S+\.\S+$/.test(email.trim())) return setErrors(['Въведете валиден имейл.'])
    try {
      await api.post(base, { email: email.trim(), crewRole: role })
      setEmail('')
      setErrors([])
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  async function remove(userId) {
    try {
      await api.del(`${base}/${userId}`)
      await load()
    } catch (err) {
      setErrors(err.messages)
    }
  }

  return (
    <section className="card panel">
      <h2>Екип</h2>
      <ErrorList errors={errors} />
      <table>
        <thead>
          <tr><th>Име</th><th>Имейл</th><th>Роля</th><th /></tr>
        </thead>
        <tbody>
          {members.map((m) => (
            <tr key={m.userId}>
              <td>{m.name}</td>
              <td>{m.email}</td>
              <td>{memberRoleLabels[m.role] ?? m.role}</td>
              <td className="right">
                {canManage && m.role !== 'Producer' && (
                  <button className="btn danger small" onClick={() => remove(m.userId)}>Премахни</button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      {canManage && (
        <form className="inline-form" onSubmit={add} noValidate>
          <input placeholder="Имейл на потребител" value={email} onChange={(e) => setEmail(e.target.value)} />
          <select value={role} onChange={(e) => setRole(e.target.value)}>
            <Options labels={crewRoleLabels} />
          </select>
          <button className="btn primary">Добави</button>
        </form>
      )}
    </section>
  )
}
