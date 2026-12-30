using Backend.Domain.Common;
using Backend.Domain.LeaveRequests;
using Backend.Domain.LeaveTypes.ValueObjects;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Domain.UnitTests.LeaveRequests;

public class LeaveRequestTests
{
	private static readonly DateTime Start = new(2026, 12, 28);

	[Fact]
	public void Create_IsPending()
	{
		UserId userId = UserId.Create();
		LeaveTypeId leaveTypeId = LeaveTypeId.Create();
		DateTime requestedAt = new(2026, 12, 24, 9, 0, 0);

		LeaveRequest request = LeaveRequest.Create(
			userId,
			leaveTypeId,
			Start,
			Start.AddDays(2),
			"가족 여행",
			requestedAt
		);

		Assert.NotEqual(default, request.Id);
		Assert.Equal(userId, request.UserId);
		Assert.Equal(leaveTypeId, request.LeaveTypeId);
		Assert.Equal(Start, request.StartDate);
		Assert.Equal(Start.AddDays(2), request.EndDate);
		Assert.Equal("가족 여행", request.RequestComments);
		Assert.Equal(requestedAt, request.DateRequested);
		Assert.Null(request.Approved);
		Assert.False(request.Cancelled);
	}

	[Fact]
	public void Create_AllowsOneDayButNotEndBeforeStart()
	{
		Assert.Equal(Start, Create(Start).EndDate);
		Assert.Throws<DomainException>(() => Create(Start.AddDays(-1)));
	}

	[Fact]
	public void Approve_SetsApproved()
	{
		LeaveRequest request = Create(Start);
		request.Approve();
		Assert.True(request.Approved);
	}

	[Fact]
	public void Reject_SetsNotApproved()
	{
		LeaveRequest request = Create(Start);
		request.Reject();
		Assert.False(request.Approved);
	}

	[Fact]
	public void Decision_CannotBeChanged()
	{
		LeaveRequest approved = Create(Start);
		approved.Approve();
		Assert.Throws<DomainException>(approved.Reject);
		Assert.True(approved.Approved);

		LeaveRequest rejected = Create(Start);
		rejected.Reject();
		Assert.Throws<DomainException>(rejected.Approve);
		Assert.False(rejected.Approved);
	}

	[Fact]
	public void Cancel_BlocksFurtherChanges()
	{
		LeaveRequest request = Create(Start);
		request.Cancel();

		Assert.True(request.Cancelled);
		Assert.Throws<DomainException>(request.Approve);
		Assert.Throws<DomainException>(request.Reject);
		Assert.Throws<DomainException>(request.Cancel);
		Assert.Null(request.Approved);
	}

	[Fact]
	public void Cancel_AllowedAfterApproval()
	{
		LeaveRequest request = Create(Start);
		request.Approve();
		request.Cancel();
		Assert.True(request.Cancelled);
	}

	private static LeaveRequest Create(DateTime endDate) =>
		LeaveRequest.Create(UserId.Create(), LeaveTypeId.Create(), Start, endDate, null, Start);
}
