using RequestTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Domain.Employees;

public class Department : Entity<int>
{
    public string Name { get; private set; } = string.Empty;

    private Department() { } // для EF

    public Department(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name is required", nameof(name));
        Name = name;
    }

    public void Rename(string name) => Name = name;
}