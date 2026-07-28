using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RequestTracker.Domain.Common;
using RequestTracker.Domain.Requests.Exceptions;

namespace RequestTracker.Domain.Requests;

public class Request : Entity<long>
{
    private static readonly Dictionary<RequestStatus, RequestStatus[]> AllowedTransitions = new()
    {
        [RequestStatus.New] = new[] { RequestStatus.InProgress },
        [RequestStatus.InProgress] = new[] { RequestStatus.Done },
        [RequestStatus.Done] = Array.Empty<RequestStatus>()
    };

    public string Number { get; private set; } = string.Empty;
    public DateTime CreatedDate { get; private set; }
    public int AuthorId { get; private set; }
    public int AssigneeId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateOnly DueDate { get; private set; }
    public RequestStatus Status { get; private set; }

    private Request() { }

    public Request(string number, int authorId, int assigneeId, string description, DateOnly dueDate)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Number is required", nameof(number));

        Number = number;
        AuthorId = authorId;
        AssigneeId = assigneeId;
        Description = description;
        DueDate = dueDate;
        CreatedDate = DateTime.UtcNow;
        Status = RequestStatus.New;
    }

    public void ChangeStatus(RequestStatus newStatus)
    {
        if (!AllowedTransitions[Status].Contains(newStatus))
            throw new InvalidStatusTransitionException(Status, newStatus);

        Status = newStatus;
    }
    public void AssignNumber(string number) => Number = number;

    public void ReassignTo(int newAssigneeId) => AssigneeId = newAssigneeId;

    public bool IsOverdue(DateOnly today) => Status != RequestStatus.Done && DueDate < today;
}