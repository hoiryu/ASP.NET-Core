using Backend.Domain.Users;

namespace Backend.Application.Common.Repositories.Dtos;

/// <summary>
/// 다른 사용자에게 공개해도 되는 정보만 담은 조회 결과
/// </summary>
public sealed record UserSummaryProjectionDto(UserId Id, string Name);
