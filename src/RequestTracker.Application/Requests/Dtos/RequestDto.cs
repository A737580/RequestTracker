using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Domain.Requests;

namespace RequestTracker.Application.Requests.Dtos;

public record RequestDto(
    long Id,
    string Number,
    DateTime CreatedDate,
    string AuthorName,
    int AssigneeId,
    string AssigneeName,
    string DepartmentName,
    string Description,
    DateOnly DueDate,
    RequestStatus Status,
    bool IsOverdue);