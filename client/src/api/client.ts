const BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5000';

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  });
  if (!res.ok) {
    const body = await res.json().catch(() => ({ error: res.statusText }));
    throw new Error(body.error ?? 'Ошибка запроса');
  }
  return res.status === 204 ? (undefined as T) : res.json();
}

export type Employee = { id: number; fullName: string; departmentName: string; positionName: string };
export type RequestStatus = 1 | 2 | 3;
export type RequestItem = {
  id: number; number: string; createdDate: string; authorName: string;
  assigneeId: number; assigneeName: string; departmentName: string;
  description: string; dueDate: string; status: RequestStatus; isOverdue: boolean;
};
export type ReportSummary = {
  byStatus: { status: RequestStatus; count: number }[];
  overdueCount: number;
  completedByAssignee: { assigneeId: number; assigneeName: string; completedCount: number }[];
};
export type BenchmarkSummary = {
  runs: { runNumber: number; elapsedMs: number; rowCount: number }[];
  minMs: number; avgMs: number; maxMs: number; rowCount: number;
};

export const api = {
  getEmployees: (departmentId?: number) =>
    request<{ items: Employee[]; total: number }>(
      `/api/employees${departmentId ? `?departmentId=${departmentId}` : ''}`),

  createEmployee: (data: { fullName: string; departmentId: number; positionId: number }) =>
    request<Employee>('/api/employees', { method: 'POST', body: JSON.stringify(data) }),

  getRequests: (params: URLSearchParams) =>
    request<{ items: RequestItem[]; total: number }>(`/api/requests?${params}`),

  createRequest: (data: { authorId: number; assigneeId: number; description: string; dueDate: string }) =>
    request<RequestItem>('/api/requests', { method: 'POST', body: JSON.stringify(data) }),

  changeStatus: (id: number, newStatus: RequestStatus) =>
    request<void>(`/api/requests/${id}/status`, { method: 'PATCH', body: JSON.stringify({ newStatus }) }),

  changeAssignee: (id: number, newAssigneeId: number) =>
    request<void>(`/api/requests/${id}/assignee`, { method: 'PATCH', body: JSON.stringify({ newAssigneeId }) }),

  getReportSummary: () => request<ReportSummary>('/api/reports/summary'),

  runBenchmark: (assigneeId: number, runs: number, indexMode?: 'none' | 'basic' | 'covering') =>
  request<BenchmarkSummary>(
    `/api/benchmark?assigneeId=${assigneeId}&runs=${runs}${indexMode ? `&indexMode=${indexMode}` : ''}`),
};