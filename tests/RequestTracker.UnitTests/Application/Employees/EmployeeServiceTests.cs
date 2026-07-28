using FluentAssertions;
using Moq;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Common.Exceptions;
using RequestTracker.Application.Employees;
using RequestTracker.Application.Employees.Dtos;
using RequestTracker.Domain.Employees;
using Xunit;

namespace RequestTracker.UnitTests.Application.Employees;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepository = new();
    private readonly Mock<IDepartmentRepository> _departmentRepository = new();
    private readonly Mock<IPositionRepository> _positionRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly EmployeeService _sut;

    public EmployeeServiceTests()
    {
        _sut = new EmployeeService(
            _employeeRepository.Object, _departmentRepository.Object, _positionRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task CreateAsync_creates_employee_when_department_and_position_exist()
    {
        var dto = new CreateEmployeeDto("Сидоров Сидор Сидорович", DepartmentId: 1, PositionId: 2);

        _departmentRepository.Setup(r => r.GetNameAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync("IT-отдел");
        _positionRepository.Setup(r => r.GetNameAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync("Разработчик");

        var result = await _sut.CreateAsync(dto);

        result.FullName.Should().Be("Сидоров Сидор Сидорович");
        result.DepartmentName.Should().Be("IT-отдел");
        result.PositionName.Should().Be("Разработчик");
        _employeeRepository.Verify(r => r.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_throws_NotFound_when_department_missing()
    {
        var dto = new CreateEmployeeDto("Сидоров Сидор", DepartmentId: 1, PositionId: 1);
        _departmentRepository.Setup(r => r.GetNameAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);

        var act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>();
        _employeeRepository.Verify(r => r.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_throws_NotFound_when_position_missing()
    {
        var dto = new CreateEmployeeDto("Сидоров Сидор", DepartmentId: 1, PositionId: 1);
        _departmentRepository.Setup(r => r.GetNameAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync("IT-отдел");
        _positionRepository.Setup(r => r.GetNameAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);

        var act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>();
        _employeeRepository.Verify(r => r.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_maps_repository_items_to_dtos()
    {
        var items = new List<EmployeeListItem> { new(1, "Иванов Иван", "IT-отдел", "Разработчик") };
        _employeeRepository
            .Setup(r => r.GetAllAsync(null, 0, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync((items, 1));

        var (result, total) = await _sut.GetAllAsync(departmentId: null, page: 1, pageSize: 50);

        total.Should().Be(1);
        result.Should().ContainSingle(e => e.FullName == "Иванов Иван");
    }
}