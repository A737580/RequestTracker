using RequestTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Domain.Employees;

public class Position : Entity<int>
{
    public string Name { get; private set; } = string.Empty;

    private Position() { }

    public Position(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Position name is required", nameof(name));
        Name = name;
    }

    public void Rename(string name) => Name = name;
}