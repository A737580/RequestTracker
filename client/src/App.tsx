import { useState } from 'react';
import { EmployeesPage } from './pages/EmployeesPage.tsx';
import { RequestsPage } from './pages/RequestsPage';
import { ReportsPage } from './pages/ReportsPage';
import { BenchmarkPage } from './pages/BenchmarkPage';
import './styles.css';

const TABS = [
  { id: 'requests', label: 'Заявки', component: RequestsPage },
  { id: 'employees', label: 'Сотрудники', component: EmployeesPage },
  { id: 'reports', label: 'Отчёты', component: ReportsPage },
  { id: 'benchmark', label: 'Замеры БД', component: BenchmarkPage },
] as const;

export default function App() {
  const [activeTab, setActiveTab] = useState<typeof TABS[number]['id']>('requests');
  const Active = TABS.find(t => t.id === activeTab)!.component;

  return (
    <div className="app">
      <h1>Учёт заявок сотрудников</h1>
      <nav className="tabs">
        {TABS.map(tab => (
          <button
            key={tab.id}
            className={tab.id === activeTab ? 'tab active' : 'tab'}
            onClick={() => setActiveTab(tab.id)}
          >
            {tab.label}
          </button>
        ))}
      </nav>
      <main><Active /></main>
    </div>
  );
}