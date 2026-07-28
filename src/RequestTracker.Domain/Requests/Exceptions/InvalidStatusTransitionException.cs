using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace RequestTracker.Domain.Requests.Exceptions;

public class InvalidStatusTransitionException : Exception
{
    public RequestStatus From { get; }
    public RequestStatus To { get; }

    public InvalidStatusTransitionException(RequestStatus from, RequestStatus to)
        : base($"Cannot change request status from '{from}' to '{to}'.")
    {
        From = from;
        To = to;
    }
}