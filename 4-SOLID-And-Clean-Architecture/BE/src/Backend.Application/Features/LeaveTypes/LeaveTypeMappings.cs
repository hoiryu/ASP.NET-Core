using Backend.Application.Features.LeaveTypes.Dtos;
using Backend.Domain.LeaveTypes;

namespace Backend.Application.Features.LeaveTypes;

/// <summary>
/// LeaveType ↔ DTO 변환
/// </summary>
internal static class LeaveTypeMappings
{
	extension(LeaveType leaveType)
	{
		public LeaveTypeResponseDto ToDto() => new(leaveType.Id.Value, leaveType.Name, leaveType.DefaultDays);
	}

	extension(IQueryable<LeaveType> source)
	{
		// DB 쿼리의 SELECT 로 변환되도록 식(Expression)으로 둔다
		public IQueryable<LeaveTypeResponseDto> ProjectToDto() =>
			source.Select(leaveType => new LeaveTypeResponseDto(leaveType.Id.Value, leaveType.Name, leaveType.DefaultDays));
	}
}
