import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { RequestItem, RequestStatus } from '../api/client';
import { StatusBadge } from '../components/StatusBadge';
const STATUS_OPTIONS: { value: RequestStatus; label: string }[] = [
  { value: 1, label: 'Новая' }, { value: 2, label: 'В работе' }, { value: 3, label: 'Выполнена' },
];

// разрешённые следующие статусы — дублируем правило домена только для UX (кнопки),
// финальную валидацию всё равно делает сервер
const NEXT_STATUS: Record<RequestStatus, RequestStatus | null> = { 1: 2, 2: 3, 3: null };

export function RequestsPage() {
  const [items, setItems] = useState<RequestItem[]>([]);
  const [total, setTotal] = useState(0);
  const [status, setStatus] = useState<string>('');
  const [assigneeId, setAssigneeId] = useState('');
  const [departmentId, setDepartmentId] = useState('');
  const [onlyOverdue, setOnlyOverdue] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = () => {
    const params = new URLSearchParams();
    if (status) params.set('status', status);
    if (assigneeId) params.set('assigneeId', assigneeId);
    if (departmentId) params.set('departmentId', departmentId);
    if (onlyOverdue) params.set('onlyOverdue', 'true');
    api.getRequests(params).then(r => { setItems(r.items); setTotal(r.total); }).catch(e => setError(e.message));
  };

  useEffect(load, [status, assigneeId, departmentId, onlyOverdue]);

  const handleAdvance = async (item: RequestItem) => {
    const next = NEXT_STATUS[item.status];
    if (!next) return;
    try {
      await api.changeStatus(item.id, next);
      load();
    } catch (e) {
      setError((e as Error).message);
    }
  };

  const handleReassign = async (item: RequestItem) => {
    const input = prompt('Id нового исполнителя:', String(item.assigneeId));
    if (!input) return;
    try {
      await api.changeAssignee(item.id, Number(input));
      load();
    } catch (e) {
      setError((e as Error).message);
    }
  };

  return (
    <div>
      <div className="filters">
        <select value={status} onChange={e => setStatus(e.target.value)}>
          <option value="">Все статусы</option>
          {STATUS_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
        </select>
        <input placeholder="Id исполнителя" value={assigneeId} onChange={e => setAssigneeId(e.target.value)} />
        <input placeholder="Id подразделения" value={departmentId} onChange={e => setDepartmentId(e.target.value)} />
        <label><input type="checkbox" checked={onlyOverdue} onChange={e => setOnlyOverdue(e.target.checked)} /> только просроченные</label>
      </div>

      {error && <div className="error">{error}</div>}

      <table>
        <thead>
          <tr><th>№</th><th>Автор</th><th>Исполнитель</th><th>Подразделение</th><th>Срок</th><th>Статус</th><th></th></tr>
        </thead>
        <tbody>
          {items.map(item => (
            <tr key={item.id} className={item.isOverdue ? 'overdue' : ''}>
              <td>{item.number}</td>
              <td>{item.authorName}</td>
              <td>{item.assigneeName}</td>
              <td>{item.departmentName}</td>
              <td>{item.dueDate}</td>
              <td><StatusBadge status={item.status} /></td>
              <td>
                {NEXT_STATUS[item.status] && (
                  <button onClick={() => handleAdvance(item)}>
                    → {STATUS_OPTIONS.find(o => o.value === NEXT_STATUS[item.status])!.label}
                  </button>
                )}
                <button onClick={() => handleReassign(item)}>Сменить исполнителя</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      <p>Всего: {total}</p>
    </div>
  );
}