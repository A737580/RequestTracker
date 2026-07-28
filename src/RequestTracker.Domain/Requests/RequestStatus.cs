using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace RequestTracker.Domain.Requests;

public enum RequestStatus
{
    New = 1,
    InProgress = 2,
    Done = 3
}