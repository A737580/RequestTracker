using RequestTracker.Domain.Requests;

namespace RequestTracker.Api.Contracts.Requests;

public record ChangeStatusRequest(RequestStatus NewStatus);