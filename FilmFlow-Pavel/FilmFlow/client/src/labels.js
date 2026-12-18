export const roleLabels = {
  Administrator: 'Администратор',
  Producer: 'Продуцент',
  CrewMember: 'Член на екипа',
}

export const statusLabels = {
  Planning: 'Планиране',
  PreProduction: 'Предпродукция',
  Shooting: 'Снимки',
  PostProduction: 'Постпродукция',
  Completed: 'Завършена',
  Cancelled: 'Отказана',
}

export const crewRoleLabels = {
  Director: 'Режисьор',
  ProductionManager: 'Продукционен мениджър',
  Cinematographer: 'Оператор',
  SoundEngineer: 'Звукорежисьор',
  Editor: 'Монтажист',
  Gaffer: 'Осветител',
  Other: 'Друго',
}

export const memberRoleLabels = { Producer: 'Продуцент', ...crewRoleLabels }

export const settingLabels = { Interior: 'Интериор', Exterior: 'Екстериор' }

export const timeLabels = { Day: 'Ден', Night: 'Нощ', Dawn: 'Зора', Dusk: 'Здрач' }

export const priorityLabels = { Low: 'Нисък', Medium: 'Среден', High: 'Висок', Urgent: 'Спешен' }

export const taskStatusLabels = {
  ToDo: 'За изпълнение',
  InProgress: 'В процес',
  Done: 'Готова',
  Blocked: 'Блокирана',
}

export function formatDate(value) {
  return value ? value.split('-').reverse().join('.') : '—'
}

export function formatMoney(value) {
  return Number(value ?? 0).toLocaleString('bg-BG', { style: 'currency', currency: 'EUR' })
}
