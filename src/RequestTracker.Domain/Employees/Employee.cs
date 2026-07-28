using RequestTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Domain.Employees;

public class Employee : Entity<int>
{
    public string FullName { get; private set; } = string.Empty;
    public int DepartmentId { get; private set; }
    public Department Department { get; private set; } = null!;
    public int PositionId { get; private set; }
    public Position Position { get; private set; } = null!;

    private Employee() { }

    public Employee(string fullName, int departmentId, int positionId)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required", nameof(fullName));

        FullName = fullName;
        DepartmentId = departmentId;
        PositionId = positionId;
    }

    public void ChangeDepartment(int departmentId) => DepartmentId = departmentId;
    public void ChangePosition(int positionId) => PositionId = positionId;
}