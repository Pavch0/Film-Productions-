export class ApiError extends Error {
  constructor(status, messages) {
    super(messages[0] ?? 'Възникна грешка.')
    this.status = status
    this.messages = messages
  }
}

const defaults = {
  401: 'Необходим е вход в системата.',
  403: 'Нямате права за това действие.',
  404: 'Записът не е намерен.',
}

function collectMessages(data, status) {
  if (data?.errors) return Object.values(data.errors).flat()
  if (data?.title) return [data.title]
  return [defaults[status] ?? 'Възникна грешка. Опитайте отново.']
}

async function request(method, url, body) {
  const res = await fetch(url, {
    method,
    credentials: 'same-origin',
    headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: body === undefined ? undefined : JSON.stringify(body),
  })

  if (res.status === 204) return null

  let data = null
  try {
    data = await res.json()
  } catch {
    data = null
  }

  if (!res.ok) throw new ApiError(res.status, collectMessages(data, res.status))
  return data
}

export const api = {
  get: (url) => request('GET', url),
  post: (url, body) => request('POST', url, body ?? {}),
  put: (url, body) => request('PUT', url, body ?? {}),
  del: (url) => request('DELETE', url),
}
