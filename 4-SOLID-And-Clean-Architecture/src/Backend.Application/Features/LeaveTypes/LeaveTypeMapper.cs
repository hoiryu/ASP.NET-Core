using Backend.Application.Features.LeaveTypes.Dtos;
using Backend.Domain;

namespace Backend.Application.Features.LeaveTypes;

[Mapper]
public static partial class LeaveTypeMapper
{
	[MapperIgnoreSource(nameof(LeaveType.CreatedAt))]
	[MapperIgnoreSource(nameof(LeaveType.UpdatedAt))]
	public static partial LeaveTypeDto ToDto(this LeaveType source);

	public static partial IQueryable<LeaveTypeDto> ProjectToDto(this IQueryable<LeaveType> source);
}
