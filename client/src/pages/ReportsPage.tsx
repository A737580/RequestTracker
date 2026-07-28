// pages/ReportsPage.tsx
import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { ReportSummary } from '../api/client';
import { StatusBadge } from '../components/StatusBadge';

const formatNumber = (n: number) => n.toLocaleString('ru-RU');

export function ReportsPage() {
  const [data, setData] = useState<ReportSummary | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [showAllAssignees, setShowAllAssignees] = useState(false);

  useEffect(() => {
    setLoading(true);
    setError(null);
    api.getReportSummary()
      .then(setData)
      .catch(e => setError((e as Error).message))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <p>Загрузка...</p>;
  if (error) return <div className="error">Ошибка загрузки отчёта: {error}</div>;
  if (!data) return null;

  const totalRequests = data.byStatus.reduce((sum, s) => sum + s.count, 0);
  const sortedAssignees = [...data.completedByAssignee].sort((a, b) => b.completedCount - a.completedCount);
  const visibleAssignees = showAllAssignees ? sortedAssignees : sortedAssignees.slice(0, 10);

  return (
    <div>
      <section>
        <h2>Заявки по статусам</h2>
        <p className="hint">Всего заявок в системе: {formatNumber(totalRequests)}</p>
        <table>
          <thead><tr><th>Статус</th><th>Количество</th><th>Доля</th></tr></thead>
          <tbody>
            {data.byStatus.map(s => (
              <tr key={s.status}>
                <td><StatusBadge status={s.status} /></td>
                <td>{formatNumber(s.count)}</td>
                <td>{((s.count / totalRequests) * 100).toFixed(1)}%</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Просроченные заявки</h2>
        <p className="hint">
          Заявки, у которых срок выполнения уже прошёл, а статус ещё не «Выполнена»
          (то есть находятся в статусе «Новая» или «В работе»).
        </p>
        <p className="big-number">{formatNumber(data.overdueCount)}</p>
        <p className="hint">
          {((data.overdueCount / totalRequests) * 100).toFixed(1)}% от общего числа заявок
        </p>
      </section>

      <section>
        <h2>Выполнено заявок по исполнителям</h2>
        <p className="hint">
          Сколько заявок в статусе «Выполнена» закрыл каждый исполнитель.
          Сотрудники без выполненных заявок в списке не показаны.
        </p>
        {sortedAssignees.length === 0 ? (
          <p className="hint">Пока нет ни одной выполненной заявки.</p>
        ) : (
          <>
            <table>
              <thead><tr><th>#</th><th>Исполнитель</th><th>Выполнено заявок</th></tr></thead>
              <tbody>
                {visibleAssignees.map((a, index) => (
                  <tr key={a.assigneeId}>
                    <td>{index + 1}</td>
                    <td>{a.assigneeName}</td>
                    <td>{formatNumber(a.completedCount)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
            {sortedAssignees.length > 10 && (
              <button onClick={() => setShowAllAssignees(v => !v)}>
                {showAllAssignees
                  ? 'Свернуть'
                  : `Показать всех (${sortedAssignees.length})`}
              </button>
            )}
          </>
        )}
      </section>
    </div>
  );
}