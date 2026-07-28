import type { RequestStatus } from '../api/client';

const LABELS: Record<RequestStatus, string> = { 1: 'Новая', 2: 'В работе', 3: 'Выполнена' };

export function StatusBadge({ status }: { status: RequestStatus }) {
  return <span className={`badge badge-${status}`}>{LABELS[status]}</span>;
}