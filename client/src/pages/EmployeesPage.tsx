import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { Employee } from '../api/client';

// Захардкожено для простоты интерфейса — в реальном приложении это отдельные
// GET /api/departments и GET /api/positions с бэкенда. Id соответствуют порядку
// заполнения в NameBank.Departments / NameBank.Positions при сидинге.
const DEPARTMENTS = [
  { id: 1, name: 'IT-отдел' }, { id: 2, name: 'Бухгалтерия' }, { id: 3, name: 'HR' },
  { id: 4, name: 'Юридический отдел' }, { id: 5, name: 'Отдел продаж' },
  { id: 6, name: 'Маркетинг' }, { id: 7, name: 'Логистика' },
  { id: 8, name: 'Служба поддержки' }, { id: 9, name: 'Производство' }, { id: 10, name: 'Аналитика' },
];

const POSITIONS = [
  { id: 1, name: 'Специалист' }, { id: 2, name: 'Старший специалист' },
  { id: 3, name: 'Ведущий специалист' }, { id: 4, name: 'Руководитель отдела' },
  { id: 5, name: 'Аналитик' }, { id: 6, name: 'Разработчик' },
  { id: 7, name: 'Тестировщик' }, { id: 8, name: 'Менеджер' },
];

export function EmployeesPage() {
  const [items, setItems] = useState<Employee[]>([]);
  const [total, setTotal] = useState(0);
  const [departmentFilter, setDepartmentFilter] = useState('');
  const [error, setError] = useState<string | null>(null);

  const [fullName, setFullName] = useState('');
  const [departmentId, setDepartmentId] = useState(String(DEPARTMENTS[0].id));
  const [positionId, setPositionId] = useState(String(POSITIONS[0].id));
  const [creating, setCreating] = useState(false);

  const load = () => {
    api.getEmployees(departmentFilter ? Number(departmentFilter) : undefined)
      .then(r => { setItems(r.items); setTotal(r.total); })
      .catch(e => setError(e.message));
  };

  useEffect(load, [departmentFilter]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!fullName.trim()) {
      setError('Укажите ФИО');
      return;
    }
    setCreating(true);
    setError(null);
    try {
      await api.createEmployee({
        fullName: fullName.trim(),
        departmentId: Number(departmentId),
        positionId: Number(positionId),
      });
      setFullName('');
      load();
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setCreating(false);
    }
  };

  return (
    <div>
      <form className="filters" onSubmit={handleCreate}>
        <input
          placeholder="ФИО нового сотрудника"
          value={fullName}
          onChange={e => setFullName(e.target.value)}
        />
        <select value={departmentId} onChange={e => setDepartmentId(e.target.value)}>
          {DEPARTMENTS.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
        </select>
        <select value={positionId} onChange={e => setPositionId(e.target.value)}>
          {POSITIONS.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
        </select>
        <button type="submit" disabled={creating}>
          {creating ? 'Создание...' : 'Добавить сотрудника'}
        </button>
      </form>

      {error && <div className="error">{error}</div>}

      <div className="filters">
        <select value={departmentFilter} onChange={e => setDepartmentFilter(e.target.value)}>
          <option value="">Все подразделения</option>
          {DEPARTMENTS.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
        </select>
      </div>

      <table>
        <thead>
          <tr><th>Id</th><th>ФИО</th><th>Подразделение</th><th>Должность</th></tr>
        </thead>
        <tbody>
          {items.map(emp => (
            <tr key={emp.id}>
              <td>{emp.id}</td>
              <td>{emp.fullName}</td>
              <td>{emp.departmentName}</td>
              <td>{emp.positionName}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <p>Всего: {total}</p>
    </div>
  );
}