using Backend.Domain.Common;

namespace Backend.Domain;

public class LeaveAllocation : BaseEntity
{
	public int NumberOfDays { get; set; }

	public int Period { get; set; }

	public Guid RequestingEmployeeId { get; set; }

	public Guid LeaveTypeId { get; set; }

	public LeaveType LeaveType { get; set; } = null!;
}
