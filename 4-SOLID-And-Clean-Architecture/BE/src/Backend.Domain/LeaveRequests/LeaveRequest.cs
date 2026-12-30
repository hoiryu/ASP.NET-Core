using Backend.Domain.Common;
using Backend.Domain.LeaveRequests.ValueObjects;
using Backend.Domain.LeaveTypes.ValueObjects;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Domain.LeaveRequests;

/// <summary>
/// 직원이 낸 휴가 신청. 승인·반려는 한 번만 할 수 있고, 취소하면 더 이상 바꿀 수 없다
/// </summary>
public sealed class LeaveRequest : AggregateRoot<LeaveRequestId>
{
	// EF Core 가 DB 에서 읽을 때 사용. 코드에서는 Create 로만 만든다
	private LeaveRequest() { }

	/// <summary>
	/// 신청한 직원
	/// </summary>
	public UserId UserId { get; private set; }

	public LeaveTypeId LeaveTypeId { get; private set; }

	public DateTime StartDate { get; private set; }

	public DateTime EndDate { get; private set; }

	public DateTime DateRequested { get; private set; }

	public string? RequestComments { get; private set; }

	/// <summary>
	/// null = 대기, true = 승인, false = 반려
	/// </summary>
	public bool? Approved { get; private set; }

	public bool Cancelled { get; private set; }

	/// <summary>
	/// 휴가 신청. 하루짜리 휴가는 시작일과 종료일이 같다
	/// </summary>
	/// <param name="dateRequested">신청 시각 (핸들러가 TimeProvider 로 넘긴다)</param>
	public static LeaveRequest Create(
		UserId userId,
		LeaveTypeId leaveTypeId,
		DateTime startDate,
		DateTime endDate,
		string? comments,
		DateTime dateRequested
	)
	{
		if (endDate < startDate)
			throw new DomainException("[LeaveRequests] EndDate can't be before StartDate");

		return new LeaveRequest
		{
			Id = LeaveRequestId.Create(),
			UserId = userId,
			LeaveTypeId = leaveTypeId,
			StartDate = startDate,
			EndDate = endDate,
			RequestComments = comments,
			DateRequested = dateRequested,
		};
	}

	public void Approve() => Decide(approved: true);

	public void Reject() => Decide(approved: false);

	/// <summary>
	/// 신청 취소. 이미 승인된 신청도 취소할 수 있다
	/// </summary>
	public void Cancel()
	{
		EnsureNotCancelled();
		Cancelled = true;
	}

	private void Decide(bool approved)
	{
		EnsureNotCancelled();
		if (Approved is not null)
			throw new DomainException("[LeaveRequests] Leave request is already approved or rejected");

		Approved = approved;
	}

	private void EnsureNotCancelled()
	{
		if (Cancelled)
			throw new DomainException("[LeaveRequests] Leave request is already cancelled");
	}
}
