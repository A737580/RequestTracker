using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Application.Requests.Dtos;

public record CreateRequestDto(
    int AuthorId,
    int AssigneeId,
    string Description,
    DateOnly DueDate);