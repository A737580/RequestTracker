using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Tools.DataGeneration;

public record EmployeeRow(int Id, string FullName, int DepartmentId, int PositionId);

public static class EmployeeGenerator
{
    public static List<EmployeeRow> Generate(int count, Random random)
    {
        var employees = new List<EmployeeRow>(count);
        for (var i = 1; i <= count; i++)
        {
            var fullName = $"{NameBank.LastNames[random.Next(NameBank.LastNames.Length)]} " +
                            $"{NameBank.FirstNames[random.Next(NameBank.FirstNames.Length)]} " +
                            $"{NameBank.FirstNames[random.Next(NameBank.FirstNames.Length)]}ович";

            employees.Add(new EmployeeRow(
                Id: i,
                FullName: fullName,
                DepartmentId: random.Next(1, NameBank.Departments.Length + 1),
                PositionId: random.Next(1, NameBank.Positions.Length + 1)));
        }
        return employees;
    }
}