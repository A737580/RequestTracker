namespace RequestTracker.Api.Contracts.Requests;

public record CreateRequestRequest(int AuthorId, int AssigneeId, string Description, DateOnly DueDate);