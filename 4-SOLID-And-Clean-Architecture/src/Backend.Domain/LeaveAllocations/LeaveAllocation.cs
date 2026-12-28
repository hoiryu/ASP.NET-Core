using Backend.Domain.Common;
using Backend.Domain.LeaveAllocations.ValueObjects;
using Backend.Domain.LeaveTypes.ValueObjects;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Domain.LeaveAllocations;

/// <summary>
/// 직원에게 기간별로 주어진 휴가 일수
/// </summary>
public sealed class LeaveAllocation : AggregateRoot<LeaveAllocationId>
{
	// EF Core 가 DB 에서 읽을 때 사용. 코드에서는 Create 로만 만든다
	private LeaveAllocation() { }

	public UserId UserId { get; private set; }

	public LeaveTypeId LeaveTypeId { get; private set; }

	public int Period { get; private set; }

	public int NumberOfDays { get; private set; }

	/// <summary>
	/// 직원에게 휴가 일수를 할당
	/// </summary>
	public static LeaveAllocation Create(UserId userId, LeaveTypeId leaveTypeId, int period, int numberOfDays) =>
		new()
		{
			Id = LeaveAllocationId.Create(),
			UserId = userId,
			LeaveTypeId = leaveTypeId,
			Period = period,
			NumberOfDays = ValidateNumberOfDays(numberOfDays),
		};

	public void ChangeNumberOfDays(int numberOfDays) => NumberOfDays = ValidateNumberOfDays(numberOfDays);

	private static int ValidateNumberOfDays(int numberOfDays) =>
		Guard.NotNegative(numberOfDays, "[LeaveAllocations] NumberOfDays can't be negative");
}
