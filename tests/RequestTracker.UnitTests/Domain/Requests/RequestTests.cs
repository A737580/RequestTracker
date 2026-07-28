using FluentAssertions;
using RequestTracker.Domain.Requests;
using RequestTracker.Domain.Requests.Exceptions;
using Xunit;

namespace RequestTracker.UnitTests.Domain.Requests;

public class RequestTests
{
    private static Request CreateRequest(DateOnly? dueDate = null) =>
        new("REQ-000001", authorId: 1, assigneeId: 2, description: "Test",
            dueDate: dueDate ?? DateOnly.FromDateTime(DateTime.UtcNow).AddDays(3));

    [Fact]
    public void New_request_has_status_New()
    {
        var request = CreateRequest();

        request.Status.Should().Be(RequestStatus.New);
    }

    [Theory]
    [InlineData(RequestStatus.New, RequestStatus.InProgress, true)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Done, true)]
    [InlineData(RequestStatus.New, RequestStatus.Done, false)]
    [InlineData(RequestStatus.Done, RequestStatus.InProgress, false)]
    [InlineData(RequestStatus.InProgress, RequestStatus.New, false)]
    public void ChangeStatus_follows_allowed_transitions_only(
        RequestStatus from, RequestStatus to, bool shouldSucceed)
    {
        var request = CreateRequest();
        if (from != RequestStatus.New)
        {
            // прогоняем через промежуточные статусы, чтобы дойти до "from"
            if (from == RequestStatus.InProgress || from == RequestStatus.Done)
                request.ChangeStatus(RequestStatus.InProgress);
            if (from == RequestStatus.Done)
                request.ChangeStatus(RequestStatus.Done);
        }

        var act = () => request.ChangeStatus(to);

        if (shouldSucceed)
        {
            act.Should().NotThrow();
            request.Status.Should().Be(to);
        }
        else
        {
            act.Should().Throw<InvalidStatusTransitionException>()
                .Which.Message.Should().Contain(from.ToString()).And.Contain(to.ToString());
        }
    }

    [Fact]
    public void IsOverdue_true_when_due_date_passed_and_not_done()
    {
        var request = CreateRequest(dueDate: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1));

        request.IsOverdue(DateOnly.FromDateTime(DateTime.UtcNow)).Should().BeTrue();
    }

    [Fact]
    public void IsOverdue_false_when_status_is_Done_even_if_due_date_passed()
    {
        var request = CreateRequest(dueDate: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1));
        request.ChangeStatus(RequestStatus.InProgress);
        request.ChangeStatus(RequestStatus.Done);

        request.IsOverdue(DateOnly.FromDateTime(DateTime.UtcNow)).Should().BeFalse();
    }

    [Fact]
    public void ReassignTo_changes_assignee_id()
    {
        var request = CreateRequest();

        request.ReassignTo(newAssigneeId: 99);

        request.AssigneeId.Should().Be(99);
    }

    [Fact]
    public void Constructor_throws_when_number_is_empty()
    {
        var act = () => new Request(" ", 1, 2, "desc", DateOnly.FromDateTime(DateTime.UtcNow));

        act.Should().Throw<ArgumentException>();
    }


[Fact]
public void IsOverdue_false_when_due_date_is_today()
{
    // граничный случай: срок "сегодня" ещё не считается просроченным (строгое неравенство)
    var request = CreateRequest(dueDate: DateOnly.FromDateTime(DateTime.UtcNow));

    request.IsOverdue(DateOnly.FromDateTime(DateTime.UtcNow)).Should().BeFalse();
}

[Fact]
public void Full_lifecycle_New_to_InProgress_to_Done_succeeds_without_exceptions()
{
    var request = CreateRequest();

    var act = () =>
    {
        request.ChangeStatus(RequestStatus.InProgress);
        request.ChangeStatus(RequestStatus.Done);
    };

    act.Should().NotThrow();
    request.Status.Should().Be(RequestStatus.Done);
}

[Fact]
public void ChangeStatus_to_same_status_is_rejected()
{
    // не входит в таблицу разрешённых переходов — "стоять на месте" не бизнес-операция
    var request = CreateRequest();

    var act = () => request.ChangeStatus(RequestStatus.New);

    act.Should().Throw<InvalidStatusTransitionException>();
}
}