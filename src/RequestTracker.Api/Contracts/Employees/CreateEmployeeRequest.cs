namespace RequestTracker.Api.Contracts.Employees;

public record CreateEmployeeRequest(string FullName, int DepartmentId, int PositionId);