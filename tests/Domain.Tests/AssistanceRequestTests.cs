using Domain.Entities;
using Domain.Enums;
using Xunit;

namespace Domain.Tests;

public class AssistanceRequestTests
{
    [Fact]
    public void Status_CanFollowTheAllowedWorkflow()
    {
        var request = new AssistanceRequest();

        request.ChangeStatus(RequestStatus.UnderReview);
        request.ChangeStatus(RequestStatus.Approved);
        request.ChangeStatus(RequestStatus.InProgress);
        request.ChangeStatus(RequestStatus.Completed);

        Assert.Equal(RequestStatus.Completed, request.Status);
    }

    [Theory]
    [InlineData(RequestStatus.Submitted)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Completed)]
    public void Status_RejectsInvalidTransitionFromSubmitted(RequestStatus target)
    {
        var request = new AssistanceRequest();

        if (target == RequestStatus.Submitted)
        {
            Assert.Throws<InvalidOperationException>(() => request.ChangeStatus(target));
            return;
        }

        Assert.Throws<InvalidOperationException>(() => request.ChangeStatus(target));
    }
}
