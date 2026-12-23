namespace Backend.Application.Features.LeaveTypes.Dtos;

public sealed record LeaveTypeDto(Guid Id, string Name, int DefaultDays);
