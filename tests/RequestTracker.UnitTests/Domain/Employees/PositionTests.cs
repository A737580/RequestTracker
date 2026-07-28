using FluentAssertions;
using RequestTracker.Domain.Employees;
using Xunit;

namespace RequestTracker.UnitTests.Domain.Employees;

public class PositionTests
{
    [Fact]
    public void Constructor_creates_position_with_name()
    {
        var position = new Position("Разработчик");

        position.Name.Should().Be("Разработчик");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_throws_when_name_is_empty(string name)
    {
        var act = () => new Position(name);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Rename_updates_name()
    {
        var position = new Position("Разработчик");

        position.Rename("Ведущий разработчик");

        position.Name.Should().Be("Ведущий разработчик");
    }
}