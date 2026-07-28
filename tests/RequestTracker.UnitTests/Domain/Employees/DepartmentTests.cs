using FluentAssertions;
using RequestTracker.Domain.Employees;
using Xunit;

namespace RequestTracker.UnitTests.Domain.Employees;

public class DepartmentTests
{
    [Fact]
    public void Constructor_creates_department_with_name()
    {
        var department = new Department("IT-отдел");

        department.Name.Should().Be("IT-отдел");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_throws_when_name_is_empty(string name)
    {
        var act = () => new Department(name);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Rename_updates_name()
    {
        var department = new Department("IT-отдел");

        department.Rename("Отдел разработки");

        department.Name.Should().Be("Отдел разработки");
    }
}