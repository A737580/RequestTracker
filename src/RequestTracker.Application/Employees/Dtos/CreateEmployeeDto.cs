using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Application.Employees.Dtos;

public record CreateEmployeeDto(string FullName, int DepartmentId, int PositionId);