using PersonManager.Domain.Entities;

namespace PersonManager.Application.Common.Repositories.Dtos;

/// <summary>
/// 사용자와 로그인 계정의 역할 (IUserRepository 조회 결과. 응답 DTO 매핑은 핸들러가 ToDto 로)
/// </summary>
public sealed record UserWithRolesProjectionDto(User User, IReadOnlyList<string> Roles);
