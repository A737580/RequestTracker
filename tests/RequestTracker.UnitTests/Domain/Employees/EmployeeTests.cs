using FluentAssertions;
using RequestTracker.Domain.Employees;
using Xunit;

namespace RequestTracker.UnitTests.Domain.Employees;

public class EmployeeTests
{
    [Fact]
    public void Constructor_creates_employee_with_given_values()
    {
        var employee = new Employee("Иванов Иван Иванович", departmentId: 1, positionId: 2);

        employee.FullName.Should().Be("Иванов Иван Иванович");
        employee.DepartmentId.Should().Be(1);
        employee.PositionId.Should().Be(2);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_throws_when_full_name_is_empty(string? fullName)
    {
        var act = () => new Employee(fullName!, 1, 1);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ChangeDepartment_updates_department_id()
    {
        var employee = new Employee("Иванов Иван Иванович", 1, 1);

        employee.ChangeDepartment(5);

        employee.DepartmentId.Should().Be(5);
    }

    [Fact]
    public void ChangePosition_updates_position_id()
    {
        var employee = new Employee("Иванов Иван Иванович", 1, 1);

        employee.ChangePosition(7);

        employee.PositionId.Should().Be(7);
    }
}