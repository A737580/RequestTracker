using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Common.Exceptions;
using RequestTracker.Application.Employees.Dtos;
using RequestTracker.Domain.Employees;

namespace RequestTracker.Application.Employees;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IPositionRepository _positionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        IPositionRepository positionRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _positionRepository = positionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, CancellationToken ct = default)
    {
        var departmentName = await _departmentRepository.GetNameAsync(dto.DepartmentId, ct)
            ?? throw new NotFoundException(nameof(Department), dto.DepartmentId);

        var positionName = await _positionRepository.GetNameAsync(dto.PositionId, ct)
            ?? throw new NotFoundException(nameof(Position), dto.PositionId);

        var employee = new Employee(dto.FullName, dto.DepartmentId, dto.PositionId);
        await _employeeRepository.AddAsync(employee, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new EmployeeDto(employee.Id, employee.FullName, departmentName, positionName);
    }

    public async Task<(IReadOnlyList<EmployeeDto> Items, int TotalCount)> GetAllAsync(
        int? departmentId, int page, int pageSize, CancellationToken ct = default)
    {
        var skip = (page - 1) * pageSize;
        var (items, total) = await _employeeRepository.GetAllAsync(departmentId, skip, pageSize, ct);

        var dtos = items.Select(i => new EmployeeDto(i.Id, i.FullName, i.DepartmentName, i.PositionName)).ToList();
        return (dtos, total);
    }
}