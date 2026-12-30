using Backend.Domain.Common;
using Backend.Domain.LeaveAllocations;
using Backend.Domain.LeaveTypes.ValueObjects;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Domain.UnitTests.LeaveAllocations;

public class LeaveAllocationTests
{
	[Fact]
	public void Create_SetsValuesAndNewId()
	{
		UserId userId = UserId.Create();
		LeaveTypeId leaveTypeId = LeaveTypeId.Create();

		LeaveAllocation allocation = LeaveAllocation.Create(userId, leaveTypeId, 2026, 15);

		Assert.NotEqual(default, allocation.Id);
		Assert.Equal(userId, allocation.UserId);
		Assert.Equal(leaveTypeId, allocation.LeaveTypeId);
		Assert.Equal(2026, allocation.Period);
		Assert.Equal(15, allocation.NumberOfDays);
	}

	[Fact]
	public void NumberOfDays_CannotBeNegative()
	{
		Assert.Throws<DomainException>(() => Create(-1));

		LeaveAllocation allocation = Create(15);
		Assert.Throws<DomainException>(() => allocation.ChangeNumberOfDays(-1));
		Assert.Equal(15, allocation.NumberOfDays);

		allocation.ChangeNumberOfDays(0);
		Assert.Equal(0, allocation.NumberOfDays);
	}

	private static LeaveAllocation Create(int numberOfDays) =>
		LeaveAllocation.Create(UserId.Create(), LeaveTypeId.Create(), 2026, numberOfDays);
}
