import { useState } from 'react';
import { api } from '../api/client';
import type { BenchmarkSummary } from '../api/client';

type IndexMode = 'none' | 'basic' | 'covering';

const SCENARIOS: { mode: IndexMode; label: string; hint: string }[] = [
  { mode: 'none', label: 'Без индекса', hint: 'Clustered Index Scan + Sort' },
  { mode: 'basic', label: 'Индекс без INCLUDE', hint: 'Index Seek + Key Lookup' },
  { mode: 'covering', label: 'Покрывающий индекс', hint: 'Index Seek (covering)' },
];

export function BenchmarkPage() {
  const [assigneeId, setAssigneeId] = useState('1');
  const [runs, setRuns] = useState('10');
  const [loadingMode, setLoadingMode] = useState<IndexMode | null>(null);
  const [results, setResults] = useState<Partial<Record<IndexMode, BenchmarkSummary>>>({});
  const [error, setError] = useState<string | null>(null);

  const handleRun = async (mode: IndexMode) => {
    setLoadingMode(mode);
    setError(null);
    try {
      const summary = await api.runBenchmark(Number(assigneeId), Number(runs), mode);
      setResults(prev => ({ ...prev, [mode]: summary }));
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setLoadingMode(null);
    }
  };

  return (
    <div>
      <p>
        Замер запроса «просроченные заявки исполнителя в статусе В работе, отсортированные по сроку».
        Каждая кнопка сначала перестраивает индекс на таблице Requests под выбранный сценарий,
        затем прогоняет замер. Построение покрывающего индекса на 1M+ строк может занять
        несколько секунд — дождитесь ответа.
      </p>

      <div className="filters">
        <input placeholder="Id исполнителя" value={assigneeId} onChange={e => setAssigneeId(e.target.value)} />
        <input placeholder="Число прогонов" value={runs} onChange={e => setRuns(e.target.value)} />
      </div>

      <div className="filters">
        {SCENARIOS.map(s => (
          <button key={s.mode} onClick={() => handleRun(s.mode)} disabled={loadingMode !== null}>
            {loadingMode === s.mode ? 'Выполняется...' : s.label}
          </button>
        ))}
      </div>

      {error && <div className="error">{error}</div>}

      <table>
        <thead>
          <tr><th>Сценарий</th><th>Ожидаемый план</th><th>Мин, мс</th><th>Среднее, мс</th><th>Макс, мс</th><th>Строк</th></tr>
        </thead>
        <tbody>
          {SCENARIOS.map(s => {
            const r = results[s.mode];
            return (
              <tr key={s.mode}>
                <td>{s.label}</td>
                <td>{s.hint}</td>
                <td>{r ? r.minMs.toFixed(1) : '—'}</td>
                <td>{r ? r.avgMs.toFixed(1) : '—'}</td>
                <td>{r ? r.maxMs.toFixed(1) : '—'}</td>
                <td>{r ? r.rowCount : '—'}</td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}