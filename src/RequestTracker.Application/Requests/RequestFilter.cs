using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Domain.Requests;

namespace RequestTracker.Application.Requests;

public record RequestFilter(
    RequestStatus? Status = null,
    int? AssigneeId = null,
    int? DepartmentId = null,
    bool OnlyOverdue = false);