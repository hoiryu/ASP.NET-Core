namespace Backend.Application.Features.LeaveTypes.Dtos;

public sealed record LeaveTypeResponseDto(Guid Id, string Name, int DefaultDays);
