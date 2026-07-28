using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Application.Employees.Dtos;

public record EmployeeDto(int Id, string FullName, string DepartmentName, string PositionName);